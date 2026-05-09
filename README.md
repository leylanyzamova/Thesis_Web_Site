# 🍴 RecipeShare — Full-Stack Recipe Sharing App

A full-stack recipe sharing platform built with **ASP.NET Core 8 Web API**, **SQL Server**, and **React + TypeScript**.

---

## Architecture

```
RecipeShare/
├── backend/
│   ├── database/
│   │   └── schema.sql              ← Raw SQL schema + seed data
│   └── RecipeShare.API/
│       ├── Controllers/
│       │   ├── AuthController.cs   ← Register, Login, Me, Update Profile
│       │   ├── RecipesController.cs← CRUD, Favorite, Rate, Comment
│       │   └── OtherControllers.cs ← Categories, Tags, Users
│       ├── Data/
│       │   └── AppDbContext.cs     ← EF Core DbContext
│       ├── DTOs/
│       │   └── Dtos.cs             ← All request/response models
│       ├── Models/
│       │   └── Entities.cs         ← Domain entities
│       ├── Services/
│       │   ├── TokenService.cs     ← JWT generation
│       │   └── RecipeService.cs    ← Business logic
│       ├── Program.cs              ← App startup & middleware
│       └── appsettings.json        ← Config (DB, JWT)
└── frontend/
    └── src/
        ├── api/index.ts            ← Axios client + TypeScript types
        ├── context/authStore.ts    ← Zustand auth state
        ├── components/
        │   ├── Layout.tsx          ← Navbar + Footer wrapper
        │   ├── RecipeCard.tsx      ← Recipe grid card
        │   ├── StarRating.tsx      ← Interactive star rating
        │   └── Pagination.tsx      ← Page navigation
        └── pages/
            ├── HomePage.tsx        ← Hero + categories + featured
            ├── ExplorePage.tsx     ← Search + filter + sort grid
            ├── RecipePage.tsx      ← Full recipe detail + cook mode
            ├── CreateRecipePage.tsx← Multi-section create form
            ├── ProfilePage.tsx     ← User profile + their recipes
            ├── FavoritesPage.tsx   ← Saved recipes
            └── LoginPage.tsx       ← Login + Register forms
```

---

## Database Schema

| Table         | Purpose                                    |
|---------------|--------------------------------------------|
| `Users`       | Authentication + profile                   |
| `Recipes`     | Core recipe data with slug routing         |
| `Ingredients` | Ordered ingredient list per recipe         |
| `Steps`       | Numbered cooking instructions              |
| `Categories`  | 8 pre-seeded categories with emojis        |
| `Tags`        | Many-to-many recipe tags                   |
| `Comments`    | Recipe comments per user                   |
| `Ratings`     | 1–5 star ratings (one per user per recipe) |
| `Favorites`   | User saved/bookmarked recipes              |
| `Follows`     | User follow relationships                  |

---

## API Endpoints

### Auth — `/api/auth`
| Method | Path         | Auth | Description           |
|--------|--------------|------|-----------------------|
| POST   | `/register`  | –    | Create account        |
| POST   | `/login`     | –    | Login + get JWT       |
| GET    | `/me`        | ✓    | Get current user      |
| PUT    | `/me`        | ✓    | Update profile        |

### Recipes — `/api/recipes`
| Method | Path                      | Auth | Description                   |
|--------|---------------------------|------|-------------------------------|
| GET    | `/`                       | –    | List recipes (filter/sort/page)|
| GET    | `/{slug}`                 | –    | Get recipe detail             |
| POST   | `/`                       | ✓    | Create recipe                 |
| PUT    | `/{id}`                   | ✓    | Update recipe (owner only)    |
| DELETE | `/{id}`                   | ✓    | Delete recipe (owner only)    |
| POST   | `/{id}/favorite`          | ✓    | Toggle favorite               |
| POST   | `/{id}/rate`              | ✓    | Rate recipe (1–5)             |
| POST   | `/{id}/comments`          | ✓    | Add comment                   |
| DELETE | `/comments/{commentId}`   | ✓    | Delete comment (owner only)   |
| GET    | `/user/{userId}`          | –    | Get user's recipes            |
| GET    | `/favorites`              | ✓    | Get my favorites              |

### Other
| Method | Path                    | Description       |
|--------|-------------------------|-------------------|
| GET    | `/api/categories`       | List categories   |
| GET    | `/api/tags`             | List tags         |
| GET    | `/api/users/{username}` | Get user profile  |

---

## 🚀 Setup & Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) (or SQL Server Express / LocalDB)
- [Node.js 18+](https://nodejs.org/) + npm

---

### Backend Setup

```bash
cd backend/RecipeShare.API

# 1. Update connection string in appsettings.json:
#    "DefaultConnection": "Server=YOUR_SERVER;Database=RecipeShareDB;..."

# 2. Install dependencies
dotnet restore

# 3. Apply EF migrations (creates DB + seeds categories)
dotnet ef migrations add InitialCreate
dotnet ef database update

# 4. Run the API
dotnet run
# → API available at https://localhost:7001
# → Swagger UI at https://localhost:7001/swagger
```

> **Tip:** Change the JWT `Key` in `appsettings.json` to a strong secret before deploying.

---

### Frontend Setup

```bash
cd frontend

# Install dependencies
npm install

# Start development server
npm run dev
# → App available at http://localhost:5173
```

> The Vite dev server proxies `/api` requests to the .NET API automatically.

---

### Build for Production

```bash
# Backend
cd backend/RecipeShare.API
dotnet publish -c Release -o ./publish

# Frontend
cd frontend
npm run build
# Output in ./dist — deploy to any static host or serve via .NET
```

---

## Features

- ✅ **JWT Authentication** — Register, login, protected routes
- ✅ **Recipe CRUD** — Create with ingredients, steps, tags, category
- ✅ **Smart Search** — Filter by name, category, difficulty, tags
- ✅ **Sorting** — By newest, most viewed, top rated
- ✅ **Favorites** — Save and view bookmarked recipes
- ✅ **Ratings** — 1–5 star rating system per user
- ✅ **Comments** — Add and delete comments
- ✅ **Cook Mode** — Click steps to mark as complete
- ✅ **Pagination** — Server-side pagination throughout
- ✅ **User Profiles** — View any chef's recipe collection
- ✅ **Swagger UI** — Interactive API docs at `/swagger`
- ✅ **Responsive** — Mobile-first design
- ✅ **Auto-migration** — DB created on first startup

---

## Tech Stack

| Layer     | Technology                                |
|-----------|-------------------------------------------|
| API       | ASP.NET Core 8 Web API                    |
| ORM       | Entity Framework Core 8 + SQL Server      |
| Auth      | JWT Bearer tokens + BCrypt password hashing|
| Frontend  | React 18 + TypeScript + Vite              |
| State     | Zustand                                   |
| HTTP      | Axios with interceptors                   |
| UI        | Custom CSS (no component library)         |
| Icons     | Lucide React                              |
| Toasts    | React Hot Toast                           |
| Docs      | Swagger / OpenAPI                         |
