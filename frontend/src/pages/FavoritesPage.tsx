import { useEffect, useState } from 'react';
import { recipesApi, type RecipeList } from '../api';
import RecipeCard from '../components/RecipeCard';
import Pagination from '../components/Pagination';
import { Heart } from 'lucide-react';
import toast from 'react-hot-toast';

export default function FavoritesPage() {
  const [recipes, setRecipes] = useState<RecipeList[]>([]);
  const [totalPages, setTotalPages] = useState(1);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);

  const load = (p: number) => {
    setLoading(true);
    recipesApi.getFavorites(p)
      .then(r => { setRecipes(r.data.items); setTotalPages(r.data.totalPages); })
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(page); }, [page]);

  const handleFavorite = async (id: number) => {
    try {
      const res = await recipesApi.favorite(id);
      if (!res.data.isFavorited) {
        setRecipes(prev => prev.filter(r => r.id !== id));
        toast.success('Removed from favorites');
      }
    } catch { toast.error('Error'); }
  };

  return (
    <div className="explore">
      <div className="explore-header">
        <div>
          <h1><Heart size={28} className="icon-accent" style={{ display: 'inline', verticalAlign: 'middle', marginRight: 8 }} />
            My Favorites
          </h1>
          <p className="explore-count">Your saved recipes</p>
        </div>
      </div>

      {loading ? (
        <div className="recipe-grid">
          {[...Array(6)].map((_, i) => <div key={i} className="skeleton-card" />)}
        </div>
      ) : recipes.length === 0 ? (
        <div className="empty-state" style={{ minHeight: '40vh' }}>
          <p>❤️ You haven't saved any recipes yet.</p>
          <p style={{ opacity: 0.6 }}>Browse recipes and click the heart to save them here.</p>
        </div>
      ) : (
        <>
          <div className="recipe-grid">
            {recipes.map(r => <RecipeCard key={r.id} recipe={r} onFavorite={handleFavorite} />)}
          </div>
          <Pagination page={page} totalPages={totalPages} onPageChange={p => { setPage(p); window.scrollTo(0, 0); }} />
        </>
      )}
    </div>
  );
}
