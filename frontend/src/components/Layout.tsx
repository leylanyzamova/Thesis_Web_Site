import { Link, Outlet, useNavigate } from 'react-router-dom';
import { useState } from 'react';
import { ChefHat, Search, Menu, X, Heart, PlusCircle, LogOut, User, Compass, ShieldCheck } from 'lucide-react';
import { useAuthStore } from '../context/authStore';
import toast from 'react-hot-toast';

export default function Layout() {
  const { user, logout } = useAuthStore();
  const navigate = useNavigate();
  const [menuOpen, setMenuOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    if (searchQuery.trim()) {
      navigate(`/explore?search=${encodeURIComponent(searchQuery.trim())}`);
      setSearchQuery('');
    }
  };

  const handleLogout = () => {
    logout();
    toast.success('Logged out');
    navigate('/');
  };

  return (
    <div className="app-shell">
      <nav className="navbar">
        <div className="nav-inner">
          <Link to="/" className="nav-logo">
            <ChefHat size={28} />
            <span>RecipeShare</span>
          </Link>

          <form className="nav-search" onSubmit={handleSearch}>
            <Search size={16} className="search-icon" />
            <input
              type="text"
              placeholder="Search recipes…"
              value={searchQuery}
              onChange={e => setSearchQuery(e.target.value)}
            />
          </form>

          <div className="nav-links">
            <Link to="/explore" className="nav-link"><Compass size={18} /> Explore</Link>
            {user ? (
              <>
                <Link to="/favorites" className="nav-link"><Heart size={18} /> Favorites</Link>
                {user.isAdmin && (
                  <Link to="/admin" className="nav-link admin-link">
                    <ShieldCheck size={18} /> Admin
                  </Link>
                )}
                <Link to="/create" className="btn-primary"><PlusCircle size={16} /> New Recipe</Link>
                <div className="nav-avatar-wrap">
                  <Link to={`/user/${user.username}`} className="nav-avatar">
                    {user.avatarUrl
                      ? <img src={user.avatarUrl} alt={user.username} />
                      : <span>{(user.displayName || user.username)[0].toUpperCase()}</span>}
                  </Link>
                  <button className="nav-link icon-btn" onClick={handleLogout} title="Logout">
                    <LogOut size={18} />
                  </button>
                </div>
              </>
            ) : (
              <>
                <Link to="/login" className="nav-link">Login</Link>
                <Link to="/register" className="btn-primary">Get Started</Link>
              </>
            )}
          </div>

          <button className="hamburger" onClick={() => setMenuOpen(m => !m)}>
            {menuOpen ? <X size={22} /> : <Menu size={22} />}
          </button>
        </div>

        {menuOpen && (
          <div className="mobile-menu">
            <Link to="/explore" onClick={() => setMenuOpen(false)}><Compass size={18}/> Explore</Link>
            {user ? (
              <>
                <Link to="/favorites" onClick={() => setMenuOpen(false)}><Heart size={18}/> Favorites</Link>
                {user.isAdmin && (
                  <Link to="/admin" onClick={() => setMenuOpen(false)}><ShieldCheck size={18}/> Admin Panel</Link>
                )}
                <Link to="/create" onClick={() => setMenuOpen(false)}><PlusCircle size={18}/> New Recipe</Link>
                <Link to={`/user/${user.username}`} onClick={() => setMenuOpen(false)}><User size={18}/> Profile</Link>
                <button onClick={() => { handleLogout(); setMenuOpen(false); }}><LogOut size={18}/> Logout</button>
              </>
            ) : (
              <>
                <Link to="/login" onClick={() => setMenuOpen(false)}>Login</Link>
                <Link to="/register" onClick={() => setMenuOpen(false)}>Get Started</Link>
              </>
            )}
          </div>
        )}
      </nav>

      <main className="page-content"><Outlet /></main>

      <footer className="footer">
        <div className="footer-inner">
          <div className="footer-brand"><ChefHat size={22} /><span>RecipeShare</span></div>
          <p className="footer-copy">© {new Date().getFullYear()} RecipeShare — Made with love & good food.</p>
        </div>
      </footer>
    </div>
  );
}