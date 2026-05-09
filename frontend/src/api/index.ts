import axios from 'axios';

// In production (Azure), VITE_API_BASE_URL = https://recipeshare-api.azurewebsites.net
// In dev it is '' and Vite's proxy forwards /api → localhost:5000
const API_BASE = import.meta.env.VITE_API_BASE_URL ?? '';

const api = axios.create({
  baseURL: `${API_BASE}/api`,
  headers: { 'Content-Type': 'application/json' },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('token');
      window.location.href = '/login';
    }
    return Promise.reject(err);
  }
);

// ── Types ──────────────────────────────────────────────────────────────────────
export interface User {
  id: number; username: string; displayName?: string; avatarUrl?: string;
  bio?: string; isAdmin: boolean; recipeCount: number;
  followerCount: number; followingCount: number; createdAt: string;
}
export interface UserProfile extends User {
  isFollowing: boolean;
}
export interface Category { id: number; name: string; slug: string; iconEmoji?: string; recipeCount: number; }
export interface Tag { id: number; name: string; slug: string; }
export interface Ingredient { id: number; name: string; amount?: string; unit?: string; sortOrder: number; }
export interface Step { id: number; stepNumber: number; instruction: string; imageUrl?: string; }
export interface Comment { id: number; content: string; author: UserSummary; createdAt: string; }
export interface UserSummary { id: number; username: string; displayName?: string; avatarUrl?: string; }

export interface RecipeList {
  id: number; title: string; slug: string; description?: string; imageUrl?: string;
  prepTimeMinutes?: number; cookTimeMinutes?: number; servings?: number; difficulty?: string;
  averageRating: number; ratingCount: number; viewCount: number; favoriteCount: number;
  author: UserSummary; category?: Category; tags: Tag[];
  approvalStatus: string; adminNote?: string; createdAt: string;
}

export interface RecipeDetail extends RecipeList {
  ingredients: Ingredient[]; steps: Step[]; comments: Comment[];
  isFavorited: boolean; userRating?: number; updatedAt: string;
}

export interface AdminRecipe {
  id: number; title: string; slug: string; imageUrl?: string; difficulty?: string;
  author: UserSummary; approvalStatus: string; adminNote?: string; createdAt: string;
}

export interface PagedResult<T> {
  items: T[]; totalCount: number; page: number; pageSize: number; totalPages: number;
}

export interface AuthResponse { token: string; user: User; }

// ── Auth ──────────────────────────────────────────────────────────────────────
export const authApi = {
  register: (data: { username: string; email: string; password: string; displayName?: string }) =>
    api.post<AuthResponse>('/auth/register', data),
  login: (data: { email: string; password: string }) =>
    api.post<AuthResponse>('/auth/login', data),
  me: () => api.get<User>('/auth/me'),
  updateProfile: (data: { displayName?: string; avatarUrl?: string; bio?: string }) =>
    api.put<User>('/auth/me', data),
};

// ── Recipes ────────────────────────────────────────────────────────────────────
export const recipesApi = {
  getAll: (params?: {
    search?: string; categoryId?: number; difficulty?: string;
    tagId?: number; sortBy?: string; page?: number; pageSize?: number;
  }) => api.get<PagedResult<RecipeList>>('/recipes', { params }),
  getBySlug: (slug: string) => api.get<RecipeDetail>(`/recipes/${slug}`),
  create: (data: any) => api.post<RecipeDetail>('/recipes', data),
  update: (id: number, data: any) => api.put<RecipeDetail>(`/recipes/${id}`, data),
  delete: (id: number) => api.delete(`/recipes/${id}`),
  favorite: (id: number) => api.post<{ isFavorited: boolean }>(`/recipes/${id}/favorite`),
  rate: (id: number, score: number) => api.post<{ averageRating: number; ratingCount: number; userRating: number }>(`/recipes/${id}/rate`, { score }),
  addComment: (id: number, content: string) => api.post<Comment>(`/recipes/${id}/comments`, { content }),
  deleteComment: (commentId: number) => api.delete(`/recipes/comments/${commentId}`),
  getByUser: (userId: number, page = 1) => api.get<PagedResult<RecipeList>>(`/recipes/user/${userId}`, { params: { page } }),
  getFavorites: (page = 1) => api.get<PagedResult<RecipeList>>('/recipes/favorites', { params: { page } }),
};

// ── Admin ──────────────────────────────────────────────────────────────────────
export const adminApi = {
  getPending: (page = 1) => api.get<PagedResult<AdminRecipe>>('/admin/recipes/pending', { params: { page } }),
  getAllRecipes: (status?: string, page = 1) => api.get<PagedResult<AdminRecipe>>('/admin/recipes', { params: { status, page } }),
  reviewRecipe: (id: number, action: 'approve' | 'reject', note?: string) =>
    api.post(`/admin/recipes/${id}/review`, { action, note }),
  getUsers: (page = 1) => api.get('/admin/users', { params: { page } }),
};

// ── Categories & Tags ─────────────────────────────────────────────────────────
export const categoriesApi = { getAll: () => api.get<Category[]>('/categories') };
export const tagsApi = { getAll: () => api.get<Tag[]>('/tags') };

// ── Users ─────────────────────────────────────────────────────────────────────
export const usersApi = {
  getByUsername: (username: string) => api.get<UserProfile>(`/users/${username}`),
  toggleFollow: (userId: number) => api.post<{ isFollowing: boolean; followerCount: number }>(`/users/${userId}/follow`),
};

export default api;