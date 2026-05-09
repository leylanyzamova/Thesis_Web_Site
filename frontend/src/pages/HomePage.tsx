import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { recipesApi, categoriesApi, type RecipeList, type Category } from '../api';
import RecipeCard from '../components/RecipeCard';
import { TrendingUp, Flame, Clock, ArrowRight } from 'lucide-react';
import toast from 'react-hot-toast';
import { useAuthStore } from '../context/authStore';

export default function HomePage() {
  const { user } = useAuthStore();
  const navigate = useNavigate();
  const [popular, setPopular] = useState<RecipeList[]>([]);
  const [newest, setNewest]   = useState<RecipeList[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      recipesApi.getAll({ sortBy: 'popular', pageSize: 6 }),
      recipesApi.getAll({ sortBy: 'newest', pageSize: 6 }),
      categoriesApi.getAll(),
    ]).then(([pop, nw, cats]) => {
      setPopular(pop.data.items);
      setNewest(nw.data.items);
      setCategories(cats.data);
    }).finally(() => setLoading(false));
  }, []);

  const handleFavorite = async (id: number) => {
    if (!user) { toast.error('Login to save favorites'); navigate('/login'); return; }
    try {
      const res = await recipesApi.favorite(id);
      toast.success(res.data.isFavorited ? 'Added to favorites!' : 'Removed from favorites');
    } catch { toast.error('Something went wrong'); }
  };

  return (
    <div className="home">
      {/* Hero */}
      <section className="hero">
        <div className="hero-bg" />
        <div className="hero-content">
          <span className="hero-eyebrow">🍴 Community Recipe Hub</span>
          <h1 className="hero-title">
            Cook Something<br />
            <span className="hero-accent">Extraordinary</span>
          </h1>
          <p className="hero-sub">
            Discover thousands of recipes shared by passionate home cooks from around the world.
          </p>
          <div className="hero-actions">
            <Link to="/explore" className="btn-primary btn-lg">Explore Recipes</Link>
            {!user && <Link to="/register" className="btn-ghost btn-lg">Share Your Recipe</Link>}
            {user && <Link to="/create" className="btn-ghost btn-lg">Share a Recipe</Link>}
          </div>
        </div>
      </section>

      {/* Categories */}
      <section className="section">
        <div className="section-header">
          <h2 className="section-title">Browse by Category</h2>
          <Link to="/explore" className="section-link">View all <ArrowRight size={16}/></Link>
        </div>
        <div className="category-grid">
          {categories.map(cat => (
            <Link key={cat.id} to={`/explore?categoryId=${cat.id}`} className="category-chip">
              <span className="cat-emoji">{cat.iconEmoji}</span>
              <span className="cat-name">{cat.name}</span>
              <span className="cat-count">{cat.recipeCount} recipes</span>
            </Link>
          ))}
        </div>
      </section>

      {/* Popular */}
      <section className="section section-alt">
        <div className="section-header">
          <h2 className="section-title"><Flame size={22} className="icon-accent" /> Most Popular</h2>
          <Link to="/explore?sortBy=popular" className="section-link">See all <ArrowRight size={16}/></Link>
        </div>
        {loading ? (
          <div className="recipe-grid skeleton-grid">
            {[...Array(6)].map((_, i) => <div key={i} className="skeleton-card" />)}
          </div>
        ) : (
          <div className="recipe-grid">
            {popular.map(r => <RecipeCard key={r.id} recipe={r} onFavorite={handleFavorite} />)}
          </div>
        )}
      </section>

      {/* Newest */}
      <section className="section">
        <div className="section-header">
          <h2 className="section-title"><Clock size={22} className="icon-accent" /> Just Added</h2>
          <Link to="/explore?sortBy=newest" className="section-link">See all <ArrowRight size={16}/></Link>
        </div>
        {loading ? (
          <div className="recipe-grid skeleton-grid">
            {[...Array(6)].map((_, i) => <div key={i} className="skeleton-card" />)}
          </div>
        ) : (
          <div className="recipe-grid">
            {newest.map(r => <RecipeCard key={r.id} recipe={r} onFavorite={handleFavorite} />)}
          </div>
        )}
      </section>

      {/* CTA */}
      {!user && (
        <section className="cta-section">
          <div className="cta-inner">
            <h2>Ready to share your recipes?</h2>
            <p>Join thousands of home chefs sharing their best dishes.</p>
            <Link to="/register" className="btn-primary btn-lg">Create Free Account</Link>
          </div>
        </section>
      )}
    </div>
  );
}
