-- =============================================
-- RecipeShare Database Schema
-- SQL Server — Matches EF Core Entity Models
-- =============================================

CREATE DATABASE RecipeShareDB;
GO

USE RecipeShareDB;
GO

-- Users Table
CREATE TABLE Users (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50)  NOT NULL UNIQUE,
    Email       NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(512) NOT NULL,
    DisplayName NVARCHAR(100),
    AvatarUrl   NVARCHAR(500),
    Bio         NVARCHAR(500),
    IsAdmin     BIT DEFAULT 0,
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2 DEFAULT GETUTCDATE()
);

-- Categories Table
CREATE TABLE Categories (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE,
    Slug        NVARCHAR(100) NOT NULL UNIQUE,
    IconEmoji   NVARCHAR(10),
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE()
);

-- Recipes Table
CREATE TABLE Recipes (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Title           NVARCHAR(200) NOT NULL,
    Slug            NVARCHAR(200) NOT NULL UNIQUE,
    Description     NVARCHAR(1000),
    ImageUrl        NVARCHAR(500),
    PrepTimeMinutes INT,
    CookTimeMinutes INT,
    Servings        INT,
    Difficulty      NVARCHAR(20) CHECK (Difficulty IN ('Easy','Medium','Hard','Expert')),
    AuthorId        INT NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    CategoryId      INT REFERENCES Categories(Id) ON DELETE SET NULL,
    IsPublished     BIT DEFAULT 0,
    ApprovalStatus  NVARCHAR(20) DEFAULT 'Pending' CHECK (ApprovalStatus IN ('Pending','Approved','Rejected')),
    AdminNote       NVARCHAR(500),
    ReviewedAt      DATETIME2,
    ViewCount       INT DEFAULT 0,
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2 DEFAULT GETUTCDATE()
);

-- Ingredients Table
CREATE TABLE Ingredients (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId    INT NOT NULL REFERENCES Recipes(Id) ON DELETE CASCADE,
    Name        NVARCHAR(200) NOT NULL,
    Amount      NVARCHAR(50),
    Unit        NVARCHAR(50),
    SortOrder   INT DEFAULT 0
);

-- Steps Table
CREATE TABLE Steps (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId    INT NOT NULL REFERENCES Recipes(Id) ON DELETE CASCADE,
    StepNumber  INT NOT NULL,
    Instruction NVARCHAR(2000) NOT NULL,
    ImageUrl    NVARCHAR(500)
);

-- Tags Table
CREATE TABLE Tags (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(50) NOT NULL UNIQUE,
    Slug    NVARCHAR(50) NOT NULL UNIQUE
);

-- RecipeTags (many-to-many)
CREATE TABLE RecipeTags (
    RecipeId INT NOT NULL REFERENCES Recipes(Id) ON DELETE CASCADE,
    TagId    INT NOT NULL REFERENCES Tags(Id) ON DELETE CASCADE,
    PRIMARY KEY (RecipeId, TagId)
);

-- Comments Table
CREATE TABLE Comments (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId    INT NOT NULL REFERENCES Recipes(Id) ON DELETE CASCADE,
    AuthorId    INT NOT NULL REFERENCES Users(Id),
    Content     NVARCHAR(2000) NOT NULL,
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2 DEFAULT GETUTCDATE()
);

-- Ratings Table
CREATE TABLE Ratings (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId    INT NOT NULL REFERENCES Recipes(Id) ON DELETE CASCADE,
    UserId      INT NOT NULL REFERENCES Users(Id),
    Score       INT NOT NULL CHECK (Score BETWEEN 1 AND 5),
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE(),
    UNIQUE (RecipeId, UserId)
);

-- Favorites Table
CREATE TABLE Favorites (
    UserId      INT NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
    RecipeId    INT NOT NULL REFERENCES Recipes(Id),
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE(),
    PRIMARY KEY (UserId, RecipeId)
);

-- Follows Table
CREATE TABLE Follows (
    FollowerId  INT NOT NULL REFERENCES Users(Id),
    FollowingId INT NOT NULL REFERENCES Users(Id),
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE(),
    PRIMARY KEY (FollowerId, FollowingId),
    CHECK (FollowerId <> FollowingId)
);

-- =============================================
-- Indexes
-- =============================================
CREATE INDEX IX_Recipes_AuthorId        ON Recipes(AuthorId);
CREATE INDEX IX_Recipes_CategoryId      ON Recipes(CategoryId);
CREATE INDEX IX_Recipes_CreatedAt       ON Recipes(CreatedAt DESC);
CREATE INDEX IX_Recipes_ApprovalStatus  ON Recipes(ApprovalStatus);
CREATE INDEX IX_Comments_RecipeId       ON Comments(RecipeId);
CREATE INDEX IX_Ratings_RecipeId        ON Ratings(RecipeId);

-- =============================================
-- Seed Data
-- =============================================
INSERT INTO Categories (Name, Slug, IconEmoji) VALUES
('Breakfast',  'breakfast',  N'🍳'),
('Lunch',      'lunch',      N'🥗'),
('Dinner',     'dinner',     N'🍽️'),
('Desserts',   'desserts',   N'🍰'),
('Snacks',     'snacks',     N'🍿'),
('Drinks',     'drinks',     N'🥤'),
('Vegan',      'vegan',      N'🌱'),
('Quick Meals','quick-meals',N'⚡');

INSERT INTO Tags (Name, Slug) VALUES
('Gluten-Free','gluten-free'),('Dairy-Free','dairy-free'),
('Keto','keto'),('Vegetarian','vegetarian'),('Spicy','spicy'),
('Kid-Friendly','kid-friendly'),('Meal Prep','meal-prep'),('30 Minutes','30-minutes'),
('Italian','italian'),('Asian','asian'),('High Protein','high-protein'),('Comfort Food','comfort-food');
GO
