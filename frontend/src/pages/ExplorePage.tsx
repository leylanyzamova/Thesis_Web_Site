import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { recipesApi, categoriesApi, tagsApi, type RecipeList, type Category, type Tag } from '../api';
import RecipeCard from '../components/RecipeCard';
import Pagination from '../components/Pagination';
import { Filter, Search, X } from 'lucide-react';
import toast from 'react-hot-toast';
import { useAuthStore } from '../context/authStore';
import { useNavigate } from 'react-router-dom';

const DIFFICULTIES = ['Easy', 'Medium', 'Hard', 'Expert'];
const SORT_OPTIONS = [
  { value: 'newest', label: 'Newest' },
  { value: 'popular', label: 'Most Viewed' },
  { value: 'rating', label: 'Top Rated' },
];

export default function ExplorePage() {
  const [sp, setSp] = useSearchParams();
  const { user } = useAuthStore();
  const navigate = useNavigate();

  const [recipes, setRecipes]     = useState<RecipeList[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [tags, setTags]           = useState<Tag[]>([]);
  const [total, setTotal]         = useState(0);
  const [totalPages, setTotalPages] = useState(1);
  const [loading, setLoading]     = useState(false);
  const [showFilters, setShowFilters] = useState(false);

  const search     = sp.get('search') || '';
  const categoryId = sp.get('categoryId') ? Number(sp.get('categoryId')) : undefined;
  const difficulty = sp.get('difficulty') || '';
  const tagId      = sp.get('tagId') ? Number(sp.get('tagId')) : undefined;
  const sortBy     = sp.get('sortBy') || 'newest';
  const page       = Number(sp.get('page') || 1);

  const setParam = (key: string, val: string | undefined) => {
    const next = new URLSearchParams(sp);
    if (val) next.set(key, val); else next.delete(key);
    next.delete('page');
    setSp(next);
  };

  useEffect(() => {
    categoriesApi.getAll().then(r => setCategories(r.data));
    tagsApi.getAll().then(r => setTags(r.data));
  }, []);

  useEffect(() => {
    setLoading(true);
    recipesApi.getAll({ search, categoryId, difficulty, tagId, sortBy, page, pageSize: 12 })
      .then(r => {
        setRecipes(r.data.items);
        setTotal(r.data.totalCount);
        setTotalPages(r.data.totalPages);
      })
      .finally(() => setLoading(false));
  }, [search, categoryId, difficulty, tagId, sortBy, page]);

  const handleFavorite = async (id: number) => {
    if (!user) { toast.error('Login to save favorites'); navigate('/login'); return; }
    try {
      const res = await recipesApi.favorite(id);
      toast.success(res.data.isFavorited ? 'Added!' : 'Removed');
    } catch { toast.error('Error'); }
  };

  const clearFilters = () => setSp({});

  const hasFilters = search || categoryId || difficulty || tagId;

  return (
    <div className="explore">
      <div className="explore-header">
        <div>
          <h1>Explore Recipes</h1>
          <p className="explore-count">{total} recipes found</p>
        </div>
        <div className="explore-controls">
          <select value={sortBy} onChange={e => setParam('sortBy', e.target.value)} className="select-input">
            {SORT_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <button className={`filter-toggle ${showFilters ? 'active' : ''}`} onClick={() => setShowFilters(f => !f)}>
            <Filter size={16} /> Filters {hasFilters ? '●' : ''}
          </button>
        </div>
      </div>

      {/* Filter Panel */}
      {showFilters && (
        <div className="filter-panel">
          <div className="filter-group">
            <label>Search</label>
            <div className="search-input-wrap">
              <Search size={14} className="search-icon" />
              <input
                type="text"
                placeholder="Recipe name…"
                defaultValue={search}
                onKeyDown={e => { if (e.key === 'Enter') setParam('search', (e.target as HTMLInputElement).value); }}
                className="text-input"
              />
            </div>
          </div>

          <div className="filter-group">
            <label>Category</label>
            <div className="filter-chips">
              {categories.map(c => (
                <button
                  key={c.id}
                  className={`chip ${categoryId === c.id ? 'active' : ''}`}
                  onClick={() => setParam('categoryId', categoryId === c.id ? undefined : String(c.id))}
                >
                  {c.iconEmoji} {c.name}
                </button>
              ))}
            </div>
          </div>

          <div className="filter-group">
            <label>Difficulty</label>
            <div className="filter-chips">
              {DIFFICULTIES.map(d => (
                <button
                  key={d}
                  className={`chip ${difficulty === d ? 'active' : ''}`}
                  onClick={() => setParam('difficulty', difficulty === d ? undefined : d)}
                >
                  {d}
                </button>
              ))}
            </div>
          </div>

          <div className="filter-group">
            <label>Tags</label>
            <div className="filter-chips">
              {tags.map(t => (
                <button
                  key={t.id}
                  className={`chip ${tagId === t.id ? 'active' : ''}`}
                  onClick={() => setParam('tagId', tagId === t.id ? undefined : String(t.id))}
                >
                  #{t.name}
                </button>
              ))}
            </div>
          </div>

          {hasFilters && (
            <button className="clear-filters" onClick={clearFilters}>
              <X size={14} /> Clear all filters
            </button>
          )}
        </div>
      )}

      {/* Grid */}
      {loading ? (
        <div className="recipe-grid">
          {[...Array(12)].map((_, i) => <div key={i} className="skeleton-card" />)}
        </div>
      ) : recipes.length === 0 ? (
        <div className="empty-state">
          <p>😕 No recipes found. Try adjusting your filters.</p>
          <button className="btn-ghost" onClick={clearFilters}>Clear filters</button>
        </div>
      ) : (
        <div className="recipe-grid">
          {recipes.map(r => <RecipeCard key={r.id} recipe={r} onFavorite={handleFavorite} />)}
        </div>
      )}

      <Pagination page={page} totalPages={totalPages} onPageChange={p => {
        const next = new URLSearchParams(sp);
        next.set('page', String(p));
        setSp(next);
        window.scrollTo(0, 0);
      }} />
    </div>
  );
}
