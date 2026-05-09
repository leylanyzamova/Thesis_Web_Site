import { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { usersApi, recipesApi, authApi, type UserProfile, type RecipeList } from '../api';
import { useAuthStore } from '../context/authStore';
import RecipeCard from '../components/RecipeCard';
import Pagination from '../components/Pagination';
import { ChefHat, Calendar, BookOpen, Users, UserPlus, UserMinus, Edit, X, Save } from 'lucide-react';
import toast from 'react-hot-toast';

export default function ProfilePage() {
  const { username } = useParams<{ username: string }>();
  const { user: me, updateUser } = useAuthStore();
  const navigate = useNavigate();
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [recipes, setRecipes] = useState<RecipeList[]>([]);
  const [totalPages, setTotalPages] = useState(1);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [followLoading, setFollowLoading] = useState(false);

  // Edit modal state
  const [editOpen, setEditOpen] = useState(false);
  const [editForm, setEditForm] = useState({ displayName: '', avatarUrl: '', bio: '' });
  const [editSaving, setEditSaving] = useState(false);

  useEffect(() => {
    if (!username) return;
    setLoading(true);
    usersApi.getByUsername(username)
      .then(r => {
        setProfile(r.data);
        return recipesApi.getByUser(r.data.id, page);
      })
      .then(r => {
        setRecipes(r.data.items);
        setTotalPages(r.data.totalPages);
      })
      .catch(() => toast.error('User not found'))
      .finally(() => setLoading(false));
  }, [username, page]);

  const handleFollow = async () => {
    if (!me) { toast.error('Login to follow users'); navigate('/login'); return; }
    if (!profile) return;
    setFollowLoading(true);
    try {
      const res = await usersApi.toggleFollow(profile.id);
      setProfile(prev => prev ? {
        ...prev,
        isFollowing: res.data.isFollowing,
        followerCount: res.data.followerCount,
      } : prev);
      toast.success(res.data.isFollowing ? 'Following!' : 'Unfollowed');
    } catch { toast.error('Something went wrong'); }
    finally { setFollowLoading(false); }
  };

  const openEditModal = () => {
    if (!profile) return;
    setEditForm({
      displayName: profile.displayName || '',
      avatarUrl: profile.avatarUrl || '',
      bio: profile.bio || '',
    });
    setEditOpen(true);
  };

  const handleEditSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setEditSaving(true);
    try {
      const res = await authApi.updateProfile({
        displayName: editForm.displayName || undefined,
        avatarUrl: editForm.avatarUrl || undefined,
        bio: editForm.bio || undefined,
      });
      // Update profile on page
      setProfile(prev => prev ? { ...prev, ...res.data } : prev);
      // Update global auth state
      if (updateUser) updateUser(res.data);
      setEditOpen(false);
      toast.success('Profile updated!');
    } catch { toast.error('Failed to update profile'); }
    finally { setEditSaving(false); }
  };

  const isMe = me?.id === profile?.id;

  if (loading) return (
    <div className="profile-page">
      <div className="profile-hero skeleton-profile-hero" />
    </div>
  );

  if (!profile) return (
    <div className="empty-state" style={{ minHeight: '50vh' }}>
      <p>😕 User not found.</p>
    </div>
  );

  return (
    <div className="profile-page">
      {/* Profile Hero */}
      <div className="profile-hero">
        <div className="profile-avatar-xl">
          {profile.avatarUrl
            ? <img src={profile.avatarUrl} alt={profile.username} />
            : <span>{(profile.displayName || profile.username)[0].toUpperCase()}</span>}
        </div>
        <div className="profile-info">
          <div className="profile-name-row">
            <h1>{profile.displayName || profile.username}</h1>
            {isMe && (
              <button className="btn-ghost btn-sm" onClick={openEditModal}>
                <Edit size={14} /> Edit Profile
              </button>
            )}
            {!isMe && me && (
              <button
                className={`btn-follow ${profile.isFollowing ? 'following' : ''}`}
                onClick={handleFollow}
                disabled={followLoading}
              >
                {profile.isFollowing
                  ? <><UserMinus size={15} /> Unfollow</>
                  : <><UserPlus size={15} /> Follow</>}
              </button>
            )}
          </div>
          <p className="profile-handle">@{profile.username}</p>
          {profile.bio && <p className="profile-bio">{profile.bio}</p>}
          <div className="profile-stats">
            <div className="stat-item">
              <BookOpen size={16} />
              <span><strong>{profile.recipeCount}</strong> Recipes</span>
            </div>
            <div className="stat-item">
              <Users size={16} />
              <span><strong>{profile.followerCount}</strong> Followers</span>
            </div>
            <div className="stat-item">
              <Users size={16} />
              <span><strong>{profile.followingCount}</strong> Following</span>
            </div>
            <div className="stat-item">
              <Calendar size={16} />
              <span>Joined {new Date(profile.createdAt).toLocaleDateString('en-US', { year: 'numeric', month: 'long' })}</span>
            </div>
          </div>
        </div>
      </div>

      {/* Recipes */}
      <div className="profile-content container">
        <h2 className="section-title">
          <ChefHat size={20} className="icon-accent" />
          {isMe ? 'Your Recipes' : `${profile.displayName || profile.username}'s Recipes`}
        </h2>

        {recipes.length === 0 ? (
          <div className="empty-state">
            <p>🍳 No recipes shared yet.</p>
          </div>
        ) : (
          <>
            <div className="recipe-grid">
              {recipes.map(r => <RecipeCard key={r.id} recipe={r} />)}
            </div>
            <Pagination page={page} totalPages={totalPages} onPageChange={p => { setPage(p); window.scrollTo(0, 0); }} />
          </>
        )}
      </div>

      {/* Edit Profile Modal */}
      {editOpen && (
        <div className="modal-overlay" onClick={() => setEditOpen(false)}>
          <div className="modal-card" onClick={e => e.stopPropagation()}>
            <div className="modal-header">
              <h2>Edit Profile</h2>
              <button className="icon-btn" onClick={() => setEditOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleEditSave} className="auth-form">
              <div className="form-group">
                <label>Display Name</label>
                <input type="text" className="text-input" placeholder="Your name"
                  value={editForm.displayName}
                  onChange={e => setEditForm(f => ({ ...f, displayName: e.target.value }))} />
              </div>
              <div className="form-group">
                <label>Avatar URL</label>
                <input type="url" className="text-input" placeholder="https://example.com/avatar.jpg"
                  value={editForm.avatarUrl}
                  onChange={e => setEditForm(f => ({ ...f, avatarUrl: e.target.value }))} />
                {editForm.avatarUrl && (
                  <div style={{ marginTop: 8, display: 'flex', justifyContent: 'center' }}>
                    <img src={editForm.avatarUrl} alt="Preview" style={{ width: 80, height: 80, borderRadius: '50%', objectFit: 'cover', border: '2px solid var(--accent)' }}
                      onError={e => (e.target as HTMLImageElement).style.display = 'none'} />
                  </div>
                )}
              </div>
              <div className="form-group">
                <label>Bio</label>
                <textarea className="text-input textarea" placeholder="Tell us about yourself…" rows={3}
                  value={editForm.bio}
                  onChange={e => setEditForm(f => ({ ...f, bio: e.target.value }))} />
              </div>
              <button type="submit" className="btn-primary btn-full" disabled={editSaving}>
                <Save size={16} /> {editSaving ? 'Saving…' : 'Save Changes'}
              </button>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
