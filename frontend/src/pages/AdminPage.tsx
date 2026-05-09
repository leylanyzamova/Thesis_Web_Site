import { useEffect, useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { adminApi, type AdminRecipe } from '../api';
import { useAuthStore } from '../context/authStore';
import { CheckCircle, XCircle, Clock, Eye, ChefHat, Users, BookOpen } from 'lucide-react';
import toast from 'react-hot-toast';

type Tab = 'pending' | 'approved' | 'rejected';

export default function AdminPage() {
  const { user } = useAuthStore();
  const navigate = useNavigate();
  const [tab, setTab] = useState<Tab>('pending');
  const [recipes, setRecipes] = useState<AdminRecipe[]>([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(true);
  const [noteMap, setNoteMap] = useState<Record<number, string>>({});

  useEffect(() => {
    if (!user?.isAdmin) { navigate('/'); return; }
    load();
  }, [tab, user]);

  const load = async () => {
    setLoading(true);
    try {
      const res = tab === 'pending'
        ? await adminApi.getPending()
        : await adminApi.getAllRecipes(tab === 'approved' ? 'Approved' : 'Rejected');
      setRecipes(res.data.items);
      setTotal(res.data.totalCount);
    } catch { toast.error('Failed to load'); }
    finally { setLoading(false); }
  };

  const handle = async (id: number, action: 'approve' | 'reject') => {
    const note = noteMap[id];
    try {
      await adminApi.reviewRecipe(id, action, note);
      toast.success(action === 'approve' ? '✅ Recipe approved & live!' : '❌ Recipe rejected');
      setRecipes(prev => prev.filter(r => r.id !== id));
      setTotal(t => t - 1);
    } catch { toast.error('Action failed'); }
  };

  if (!user?.isAdmin) return null;

  const STATUS_ICON = {
    Pending:  <Clock size={14} className="status-pending" />,
    Approved: <CheckCircle size={14} className="status-approved" />,
    Rejected: <XCircle size={14} className="status-rejected" />,
  };

  return (
    <div className="admin-page">
      <div className="admin-header">
        <div className="admin-title">
          <ChefHat size={28} />
          <div>
            <h1>Admin Dashboard</h1>
            <p>Review and manage submitted recipes</p>
          </div>
        </div>
      </div>

      {/* Tabs */}
      <div className="admin-tabs">
        {(['pending','approved','rejected'] as Tab[]).map(t => (
          <button key={t} className={`admin-tab ${tab === t ? 'active' : ''}`} onClick={() => setTab(t)}>
            {t === 'pending' && <Clock size={15}/>}
            {t === 'approved' && <CheckCircle size={15}/>}
            {t === 'rejected' && <XCircle size={15}/>}
            {t.charAt(0).toUpperCase() + t.slice(1)}
            {t === tab && total > 0 && <span className="tab-count">{total}</span>}
          </button>
        ))}
      </div>

      {/* Recipe list */}
      {loading ? (
        <div className="admin-list">
          {[...Array(3)].map((_, i) => <div key={i} className="skeleton-card" style={{height:120}} />)}
        </div>
      ) : recipes.length === 0 ? (
        <div className="empty-state" style={{minHeight:'30vh'}}>
          <p>{tab === 'pending' ? '🎉 No recipes waiting for review!' : `No ${tab} recipes.`}</p>
        </div>
      ) : (
        <div className="admin-list">
          {recipes.map(recipe => (
            <div key={recipe.id} className="admin-recipe-card">
              {/* Image */}
              <div className="admin-recipe-img">
                {recipe.imageUrl
                  ? <img src={recipe.imageUrl} alt={recipe.title}
                      onError={(e) => { (e.target as HTMLImageElement).style.display='none'; }} />
                  : <div className="admin-no-img"><ChefHat size={24}/></div>}
              </div>

              {/* Info */}
              <div className="admin-recipe-info">
                <div className="admin-recipe-top">
                  <Link to={`/recipe/${recipe.slug}`} className="admin-recipe-title" target="_blank">
                    {recipe.title}
                  </Link>
                  <span className={`approval-badge ${recipe.approvalStatus.toLowerCase()}`}>
                    {STATUS_ICON[recipe.approvalStatus as keyof typeof STATUS_ICON]}
                    {recipe.approvalStatus}
                  </span>
                </div>

                <div className="admin-recipe-meta">
                  <span>By <strong>{recipe.author.displayName || recipe.author.username}</strong></span>
                  {recipe.difficulty && <span className="meta-dot">·</span>}
                  {recipe.difficulty && <span>{recipe.difficulty}</span>}
                  <span className="meta-dot">·</span>
                  <span>{new Date(recipe.createdAt).toLocaleDateString()}</span>
                  <Link to={`/recipe/${recipe.slug}`} target="_blank" className="preview-link">
                    <Eye size={13}/> Preview
                  </Link>
                </div>

                {recipe.adminNote && tab !== 'pending' && (
                  <p className="admin-note-display">Note: {recipe.adminNote}</p>
                )}

                {/* Action area — only for pending */}
                {tab === 'pending' && (
                  <div className="admin-actions">
                    <input
                      type="text"
                      className="text-input admin-note-input"
                      placeholder="Optional note to author (e.g. great recipe! / needs more detail)"
                      value={noteMap[recipe.id] || ''}
                      onChange={e => setNoteMap(prev => ({ ...prev, [recipe.id]: e.target.value }))}
                    />
                    <div className="admin-btns">
                      <button className="btn-approve" onClick={() => handle(recipe.id, 'approve')}>
                        <CheckCircle size={16}/> Approve
                      </button>
                      <button className="btn-reject" onClick={() => handle(recipe.id, 'reject')}>
                        <XCircle size={16}/> Reject
                      </button>
                    </div>
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}