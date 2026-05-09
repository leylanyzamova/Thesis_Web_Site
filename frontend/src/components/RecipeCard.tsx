import { Link } from 'react-router-dom';
import { Clock, Users, Star, Heart, Eye } from 'lucide-react';
import type { RecipeList } from '../api';

interface Props {
  recipe: RecipeList;
  onFavorite?: (id: number) => void;
}

const DIFFICULTY_COLOR: Record<string, string> = {
  Easy: '#6db87f', Medium: '#c8a96e', Hard: '#e0845c', Expert: '#e05c5c',
};

const CATEGORY_COLORS: Record<string, string> = {
  Breakfast: '#c8823a', Lunch: '#5a9e6f', Dinner: '#7a5c9e',
  Desserts: '#c85a8e', Snacks: '#c8a93a', Drinks: '#3a8ec8',
  Vegan: '#5a9e5a', 'Quick Meals': '#c86a3a',
};

function getFallbackBg(category?: string): string {
  const color = CATEGORY_COLORS[category || ''] || '#6b5a3a';
  // SVG data URI — always works, no network needed
  const svg = `<svg xmlns='http://www.w3.org/2000/svg' width='600' height='400'>
    <defs><linearGradient id='g' x1='0' y1='0' x2='1' y2='1'>
      <stop offset='0%' stop-color='${color}' stop-opacity='0.7'/>
      <stop offset='100%' stop-color='%23111' stop-opacity='1'/>
    </linearGradient></defs>
    <rect width='600' height='400' fill='url(%23g)'/>
    <text x='300' y='210' font-family='serif' font-size='64' fill='white' opacity='0.4' text-anchor='middle'>🍽</text>
  </svg>`;
  return `data:image/svg+xml,${svg.replace(/\n\s*/g, '').replace(/#/g, '%23')}`;
}

export default function RecipeCard({ recipe, onFavorite }: Props) {
  const totalTime = (recipe.prepTimeMinutes ?? 0) + (recipe.cookTimeMinutes ?? 0);
  const fallbackSrc = getFallbackBg(recipe.category?.name);

  return (
    <article className="recipe-card">
      <Link to={`/recipe/${recipe.slug}`} className="card-img-wrap">
        <img
          src={recipe.imageUrl || fallbackSrc}
          alt={recipe.title}
          loading="lazy"
          referrerPolicy="no-referrer"
          onError={(e) => { (e.target as HTMLImageElement).src = fallbackSrc; }}
        />
        {recipe.difficulty && (
          <span className="card-badge" style={{ background: DIFFICULTY_COLOR[recipe.difficulty] || '#888' }}>
            {recipe.difficulty}
          </span>
        )}
        {recipe.category && (
          <span className="card-category">{recipe.category.iconEmoji} {recipe.category.name}</span>
        )}
      </Link>

      <div className="card-body">
        <Link to={`/recipe/${recipe.slug}`} className="card-title">{recipe.title}</Link>
        {recipe.description && (
          <p className="card-desc">{recipe.description.slice(0, 80)}{recipe.description.length > 80 ? '…' : ''}</p>
        )}

        <div className="card-meta">
          {totalTime > 0 && (
            <span><Clock size={13} /> {totalTime}m</span>
          )}
          {recipe.servings && (
            <span><Users size={13} /> {recipe.servings}</span>
          )}
          {recipe.averageRating > 0 && (
            <span className="card-rating">
              <Star size={13} fill="currentColor" /> {recipe.averageRating.toFixed(1)}
            </span>
          )}
          <span><Eye size={13} /> {recipe.viewCount}</span>
        </div>

        <div className="card-footer">
          <Link to={`/user/${recipe.author.username}`} className="card-author">
            <div className="author-avatar">
              {recipe.author.avatarUrl
                ? <img src={recipe.author.avatarUrl} alt={recipe.author.username} />
                : <span>{(recipe.author.displayName || recipe.author.username)[0].toUpperCase()}</span>}
            </div>
            <span>{recipe.author.displayName || recipe.author.username}</span>
          </Link>
          {onFavorite && (
            <button
              className="fav-btn"
              onClick={(e) => { e.preventDefault(); onFavorite(recipe.id); }}
              title="Favorite"
            >
              <Heart size={16} />
              <span>{recipe.favoriteCount}</span>
            </button>
          )}
        </div>
      </div>
    </article>
  );
}
