import { useEffect, useState } from 'react';
import { useParams, Link, useNavigate } from 'react-router-dom';
import { recipesApi, type RecipeDetail } from '../api';
import { useAuthStore } from '../context/authStore';
import StarRating from '../components/StarRating';
import {
  Clock, Users, Heart, Eye, Trash2, Edit, ChefHat,
  CheckCircle2, MessageCircle, Star, Lock, AlertCircle, XCircle
} from 'lucide-react';
import toast from 'react-hot-toast';

const CATEGORY_COLORS: Record<string, string> = {
  Breakfast: '#c8823a', Lunch: '#5a9e6f', Dinner: '#7a5c9e',
  Desserts: '#c85a8e', Snacks: '#c8a93a', Drinks: '#3a8ec8',
  Vegan: '#5a9e5a', 'Quick Meals': '#c86a3a',
};
function getHeroFallback(category?: string): string {
  const color = CATEGORY_COLORS[category || ''] || '#6b5a3a';
  const svg = `<svg xmlns='http://www.w3.org/2000/svg' width='1200' height='600'><defs><linearGradient id='g' x1='0' y1='0' x2='1' y2='1'><stop offset='0%' stop-color='${color}' stop-opacity='0.8'/><stop offset='100%' stop-color='%23111' stop-opacity='1'/></linearGradient></defs><rect width='1200' height='600' fill='url(%23g)'/><text x='600' y='320' font-family='serif' font-size='120' fill='white' opacity='0.25' text-anchor='middle'>🍽</text></svg>`;
  return `data:image/svg+xml,${svg.replace(/#/g, '%23')}`;
}
const DIFFICULTY_COLOR: Record<string, string> = {
  Easy: '#6db87f', Medium: '#c8a96e', Hard: '#e0845c', Expert: '#e05c5c',
};

export default function RecipePage() {
  const { slug } = useParams<{ slug: string }>();
  const { user } = useAuthStore();
  const navigate = useNavigate();
  const [recipe, setRecipe] = useState<RecipeDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [comment, setComment] = useState('');
  const [completedSteps, setCompletedSteps] = useState<Set<number>>(new Set());
  const [submittingComment, setSubmittingComment] = useState(false);

  useEffect(() => {
    if (!slug) return;
    setLoading(true);
    recipesApi.getBySlug(slug)
      .then(r => setRecipe(r.data))
      .catch(() => navigate('/explore'))
      .finally(() => setLoading(false));
  }, [slug]);

  const requireLogin = (action: string) => {
    toast.error(`Please log in to ${action}`);
    navigate('/login');
  };

  const handleFavorite = async () => {
    if (!user) { requireLogin('save favorites'); return; }
    if (!recipe) return;
    try {
      const res = await recipesApi.favorite(recipe.id);
      setRecipe(prev => prev ? {
        ...prev,
        isFavorited: res.data.isFavorited,
        favoriteCount: prev.favoriteCount + (res.data.isFavorited ? 1 : -1)
      } : prev);
      toast.success(res.data.isFavorited ? '❤️ Saved to favorites!' : 'Removed from favorites');
    } catch { toast.error('Something went wrong'); }
  };

  const handleRate = async (score: number) => {
    if (!user) { requireLogin('rate recipes'); return; }
    if (!recipe) return;
    try {
      const res = await recipesApi.rate(recipe.id, score);
      setRecipe(prev => prev ? {
        ...prev,
        averageRating: res.data.averageRating,
        ratingCount: res.data.ratingCount,
        userRating: res.data.userRating
      } : prev);
      toast.success('⭐ Rating saved!');
    } catch { toast.error('Something went wrong'); }
  };

  const handleComment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user) { requireLogin('comment'); return; }
    if (!comment.trim() || !recipe) return;
    setSubmittingComment(true);
    try {
      const res = await recipesApi.addComment(recipe.id, comment);
      setRecipe(prev => prev ? { ...prev, comments: [...prev.comments, res.data] } : prev);
      setComment('');
      toast.success('Comment posted!');
    } catch { toast.error('Something went wrong'); }
    finally { setSubmittingComment(false); }
  };

  const handleDeleteComment = async (commentId: number) => {
    if (!recipe) return;
    try {
      await recipesApi.deleteComment(commentId);
      setRecipe(prev => prev ? { ...prev, comments: prev.comments.filter(c => c.id !== commentId) } : prev);
      toast.success('Comment deleted');
    } catch { toast.error('Something went wrong'); }
  };

  const handleDelete = async () => {
    if (!recipe || !confirm('Delete this recipe permanently?')) return;
    try {
      await recipesApi.delete(recipe.id);
      toast.success('Recipe deleted');
      navigate('/');
    } catch { toast.error('Something went wrong'); }
  };

  const toggleStep = (stepNum: number) => {
    setCompletedSteps(prev => {
      const next = new Set(prev);
      next.has(stepNum) ? next.delete(stepNum) : next.add(stepNum);
      return next;
    });
  };

  if (loading) return (
    <div className="recipe-detail-loading">
      <div className="skeleton-hero" />
      <div className="container">
        <div className="skeleton-text" style={{marginTop:40}} />
        <div className="skeleton-text short" />
      </div>
    </div>
  );

  if (!recipe) return null;

  const totalTime = (recipe.prepTimeMinutes ?? 0) + (recipe.cookTimeMinutes ?? 0);
  const isOwner = user?.id === recipe.author.id;
  const isPending = recipe.approvalStatus === 'Pending';
  const isRejected = recipe.approvalStatus === 'Rejected';
  const canSeeStatus = isOwner || user?.isAdmin;

  return (
    <div className="recipe-detail">
      {/* Hero */}
      <div className="rd-hero">
        <img src={recipe.imageUrl || getHeroFallback(recipe.category?.name)} alt={recipe.title}
          referrerPolicy="no-referrer"
          onError={(e) => { (e.target as HTMLImageElement).src = getHeroFallback(recipe.category?.name); }} />
        <div className="rd-hero-overlay" />
        <div className="rd-hero-content">
          {recipe.category && (
            <Link to={`/explore?categoryId=${recipe.category.id}`} className="rd-category">
              {recipe.category.iconEmoji} {recipe.category.name}
            </Link>
          )}
          <h1 className="rd-title">{recipe.title}</h1>
          <div className="rd-meta">
            {recipe.difficulty && (
              <span className="rd-badge" style={{ background: DIFFICULTY_COLOR[recipe.difficulty] }}>
                {recipe.difficulty}
              </span>
            )}
            {totalTime > 0 && <span><Clock size={15}/> {totalTime} min</span>}
            {recipe.servings && <span><Users size={15}/> {recipe.servings} servings</span>}
            <span><Eye size={15}/> {recipe.viewCount} views</span>
          </div>
        </div>
      </div>

      <div className="rd-body container">
        <div className="rd-main">

          {/* Status banner for owner/admin */}
          {canSeeStatus && isPending && (
            <div className="recipe-status-banner pending">
              <AlertCircle size={18}/>
              <div>
                <strong>Awaiting admin review.</strong> Your recipe is not yet visible to the public.
                Once our team approves it, it will appear on the site.
              </div>
            </div>
          )}
          {canSeeStatus && isRejected && (
            <div className="recipe-status-banner rejected">
              <XCircle size={18}/>
              <div>
                <strong>Recipe not approved.</strong>
                {recipe.adminNote && <> Admin note: <em>{recipe.adminNote}</em></>}
                {' '}You can edit and resubmit.
              </div>
            </div>
          )}

          {/* Author row */}
          <div className="rd-author-row">
            <Link to={`/user/${recipe.author.username}`} className="rd-author">
              <div className="author-avatar lg">
                {recipe.author.avatarUrl
                  ? <img src={recipe.author.avatarUrl} alt={recipe.author.username}/>
                  : <span>{(recipe.author.displayName||recipe.author.username)[0].toUpperCase()}</span>}
              </div>
              <div>
                <p className="author-name">{recipe.author.displayName||recipe.author.username}</p>
                <p className="author-handle">@{recipe.author.username}</p>
              </div>
            </Link>
            <div className="rd-actions">
              <button
                className={`action-btn fav-action ${recipe.isFavorited ? 'favorited' : ''}`}
                onClick={handleFavorite}
                title={user ? 'Save to favorites' : 'Login to favorite'}
              >
                {!user && <Lock size={14}/>}
                <Heart size={18} fill={recipe.isFavorited ? 'currentColor' : 'none'} />
                <span>{recipe.favoriteCount}</span>
              </button>
              {isOwner && (
                <>
                  <Link to={`/recipe/${recipe.slug}/edit`} className="action-btn" title="Edit recipe">
                    <Edit size={18} />
                  </Link>
                  <button className="action-btn danger" onClick={handleDelete} title="Delete recipe">
                    <Trash2 size={18} />
                  </button>
                </>
              )}
            </div>
          </div>

          {recipe.description && <p className="rd-description">{recipe.description}</p>}

          {recipe.tags.length > 0 && (
            <div className="rd-tags">
              {recipe.tags.map(t => (
                <Link key={t.id} to={`/explore?tagId=${t.id}`} className="tag-pill">#{t.name}</Link>
              ))}
            </div>
          )}

          {/* Rating */}
          <div className="rd-rating-section">
            <div className="rd-rating-display">
              <Star size={22} fill="currentColor" className="star-icon" />
              <span className="rating-score">
                {recipe.averageRating > 0 ? recipe.averageRating.toFixed(1) : '—'}
              </span>
              <span className="rating-count">({recipe.ratingCount} ratings)</span>
            </div>
            {user ? (
              <div className="rd-rate">
                <span>Your rating:</span>
                <StarRating value={recipe.userRating ?? 0} onChange={handleRate} size={22}/>
              </div>
            ) : (
              <Link to="/login" className="rd-login-prompt">
                <Lock size={14}/> Log in to rate
              </Link>
            )}
          </div>

          {/* Ingredients */}
          <section className="rd-section">
            <h2>Ingredients</h2>
            {recipe.ingredients.length === 0
              ? <p style={{color:'var(--text-3)'}}>No ingredients listed.</p>
              : (
                <ul className="ingredient-list">
                  {recipe.ingredients.map(ing => (
                    <li key={ing.id} className="ingredient-item">
                      <span className="ing-bullet"/>
                      <span className="ing-amount">{ing.amount} {ing.unit}</span>
                      <span className="ing-name">{ing.name}</span>
                    </li>
                  ))}
                </ul>
              )}
          </section>

          {/* Steps */}
          <section className="rd-section">
            <h2>Instructions</h2>
            {recipe.steps.length === 0
              ? <p style={{color:'var(--text-3)'}}>No steps listed.</p>
              : (
                <div className="step-list">
                  {recipe.steps.map(step => (
                    <div
                      key={step.id}
                      className={`step-item ${completedSteps.has(step.stepNumber) ? 'completed' : ''}`}
                      onClick={() => toggleStep(step.stepNumber)}
                    >
                      <div className="step-num">
                        {completedSteps.has(step.stepNumber)
                          ? <CheckCircle2 size={28} className="step-check"/>
                          : <span>{step.stepNumber}</span>}
                      </div>
                      <div className="step-content">
                        <p>{step.instruction}</p>
                        {step.imageUrl && <img src={step.imageUrl} alt={`Step ${step.stepNumber}`} className="step-img"/>}
                      </div>
                    </div>
                  ))}
                </div>
              )}
          </section>

          {/* Comments */}
          <section className="rd-section">
            <h2><MessageCircle size={20}/> Comments ({recipe.comments.length})</h2>

            {user ? (
              <form className="comment-form" onSubmit={handleComment}>
                <div className="comment-input-row">
                  <div className="author-avatar sm">
                    {user.avatarUrl
                      ? <img src={user.avatarUrl} alt={user.username}/>
                      : <span>{(user.displayName||user.username)[0].toUpperCase()}</span>}
                  </div>
                  <textarea
                    value={comment} onChange={e => setComment(e.target.value)}
                    placeholder="Share your thoughts, tips, or modifications…"
                    className="comment-textarea text-input" rows={2}
                  />
                </div>
                <div className="comment-form-footer">
                  <button type="submit" className="btn-primary" disabled={!comment.trim()||submittingComment}>
                    {submittingComment ? 'Posting…' : 'Post Comment'}
                  </button>
                </div>
              </form>
            ) : (
              <Link to="/login" className="comment-login-prompt">
                <Lock size={16}/> Log in to leave a comment
              </Link>
            )}

            <div className="comment-list">
              {recipe.comments.length === 0 && (
                <p className="no-comments">No comments yet. Be the first!</p>
              )}
              {recipe.comments.map(c => (
                <div key={c.id} className="comment-item">
                  <div className="author-avatar sm">
                    {c.author.avatarUrl
                      ? <img src={c.author.avatarUrl} alt={c.author.username}/>
                      : <span>{(c.author.displayName||c.author.username)[0].toUpperCase()}</span>}
                  </div>
                  <div className="comment-body">
                    <div className="comment-header">
                      <Link to={`/user/${c.author.username}`} className="comment-author">
                        {c.author.displayName||c.author.username}
                      </Link>
                      <span className="comment-date">{new Date(c.createdAt).toLocaleDateString()}</span>
                    </div>
                    <p className="comment-text">{c.content}</p>
                  </div>
                  {user?.id === c.author.id && (
                    <button className="comment-delete" onClick={() => handleDeleteComment(c.id)}>
                      <Trash2 size={14}/>
                    </button>
                  )}
                </div>
              ))}
            </div>
          </section>
        </div>

        {/* Sidebar */}
        <aside className="rd-sidebar">
          <div className="sidebar-card">
            <h3><ChefHat size={18}/> Quick Info</h3>
            <div className="info-grid">
              {recipe.prepTimeMinutes && (
                <div className="info-item">
                  <span className="info-label">Prep Time</span>
                  <span className="info-val">{recipe.prepTimeMinutes} min</span>
                </div>
              )}
              {recipe.cookTimeMinutes && (
                <div className="info-item">
                  <span className="info-label">Cook Time</span>
                  <span className="info-val">{recipe.cookTimeMinutes} min</span>
                </div>
              )}
              {totalTime > 0 && (
                <div className="info-item">
                  <span className="info-label">Total Time</span>
                  <span className="info-val">{totalTime} min</span>
                </div>
              )}
              {recipe.servings && (
                <div className="info-item">
                  <span className="info-label">Servings</span>
                  <span className="info-val">{recipe.servings}</span>
                </div>
              )}
              {recipe.difficulty && (
                <div className="info-item">
                  <span className="info-label">Difficulty</span>
                  <span className="info-val" style={{color:DIFFICULTY_COLOR[recipe.difficulty]}}>
                    {recipe.difficulty}
                  </span>
                </div>
              )}
            </div>
          </div>

          <div className="sidebar-card author-card">
            <h3>About the Chef</h3>
            <Link to={`/user/${recipe.author.username}`} className="sidebar-author">
              <div className="author-avatar xl">
                {recipe.author.avatarUrl
                  ? <img src={recipe.author.avatarUrl} alt={recipe.author.username}/>
                  : <span>{(recipe.author.displayName||recipe.author.username)[0].toUpperCase()}</span>}
              </div>
              <p className="author-name">{recipe.author.displayName||recipe.author.username}</p>
              <p className="author-handle">@{recipe.author.username}</p>
            </Link>
          </div>

          {!user && (
            <div className="sidebar-card signin-card">
              <h3>Join RecipeShare</h3>
              <p>Sign up free to save favorites, rate recipes, and share your own.</p>
              <Link to="/register" className="btn-primary btn-full" style={{marginTop:12}}>Create Account</Link>
              <Link to="/login" className="btn-ghost btn-full" style={{marginTop:8}}>Sign In</Link>
            </div>
          )}
        </aside>
      </div>
    </div>
  );
}