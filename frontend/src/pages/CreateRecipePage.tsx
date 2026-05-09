import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { recipesApi, categoriesApi, tagsApi, type Category, type Tag } from '../api';
import { useAuthStore } from '../context/authStore';
import { Plus, Trash2, GripVertical, ChefHat } from 'lucide-react';
import toast from 'react-hot-toast';

interface IngredientForm { name: string; amount: string; unit: string; }
interface StepForm { instruction: string; imageUrl: string; }

const DIFFICULTIES = ['Easy', 'Medium', 'Hard', 'Expert'];

export default function CreateRecipePage() {
  const navigate = useNavigate();
  const { user } = useAuthStore();

  const [categories, setCategories] = useState<Category[]>([]);
  const [tags, setTags] = useState<Tag[]>([]);
  const [loading, setLoading] = useState(false);

  const [form, setForm] = useState({
    title: '', description: '', imageUrl: '',
    prepTimeMinutes: '', cookTimeMinutes: '', servings: '',
    difficulty: '', categoryId: '', isPublished: true,
  });
  const [ingredients, setIngredients] = useState<IngredientForm[]>([
    { name: '', amount: '', unit: '' }
  ]);
  const [steps, setSteps] = useState<StepForm[]>([{ instruction: '', imageUrl: '' }]);
  const [selectedTags, setSelectedTags] = useState<number[]>([]);

  useEffect(() => {
    categoriesApi.getAll().then(r => setCategories(r.data));
    tagsApi.getAll().then(r => setTags(r.data));
  }, []);

  const setField = (key: string, value: any) => setForm(f => ({ ...f, [key]: value }));

  const addIngredient = () => setIngredients(p => [...p, { name: '', amount: '', unit: '' }]);
  const removeIngredient = (i: number) => setIngredients(p => p.filter((_, idx) => idx !== i));
  const updateIngredient = (i: number, key: keyof IngredientForm, val: string) =>
    setIngredients(p => p.map((ing, idx) => idx === i ? { ...ing, [key]: val } : ing));

  const addStep = () => setSteps(p => [...p, { instruction: '', imageUrl: '' }]);
  const removeStep = (i: number) => setSteps(p => p.filter((_, idx) => idx !== i));
  const updateStep = (i: number, key: keyof StepForm, val: string) =>
    setSteps(p => p.map((s, idx) => idx === i ? { ...s, [key]: val } : s));

  const toggleTag = (id: number) =>
    setSelectedTags(p => p.includes(id) ? p.filter(t => t !== id) : [...p, id]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.title.trim()) { toast.error('Title is required'); return; }
    if (ingredients.every(i => !i.name.trim())) { toast.error('Add at least one ingredient'); return; }
    if (steps.every(s => !s.instruction.trim())) { toast.error('Add at least one step'); return; }

    setLoading(true);
    try {
      const payload = {
        title: form.title.trim(),
        description: form.description || null,
        imageUrl: form.imageUrl || null,
        prepTimeMinutes: form.prepTimeMinutes ? Number(form.prepTimeMinutes) : null,
        cookTimeMinutes: form.cookTimeMinutes ? Number(form.cookTimeMinutes) : null,
        servings: form.servings ? Number(form.servings) : null,
        difficulty: form.difficulty || null,
        categoryId: form.categoryId ? Number(form.categoryId) : null,
        isPublished: form.isPublished,
        ingredients: ingredients.filter(i => i.name.trim()).map((i, idx) => ({
          name: i.name.trim(), amount: i.amount || null, unit: i.unit || null, sortOrder: idx
        })),
        steps: steps.filter(s => s.instruction.trim()).map((s, idx) => ({
          stepNumber: idx + 1, instruction: s.instruction.trim(), imageUrl: s.imageUrl || null
        })),
        tagIds: selectedTags,
      };

      const res = await recipesApi.create(payload);
      toast.success('🎉 Recipe published!');
      navigate(`/recipe/${res.data.slug}`);
    } catch (err: any) {
      toast.error(err?.response?.data?.message || 'Failed to create recipe');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="create-page">
      <div className="create-header">
        <ChefHat size={32} />
        <div>
          <h1>Share Your Recipe</h1>
          <p>Let the community taste your creation</p>
        </div>
      </div>

      <form onSubmit={handleSubmit} className="create-form">
        {/* Basic Info */}
        <section className="form-section">
          <h2 className="form-section-title">Basic Information</h2>

          <div className="form-group">
            <label>Recipe Title *</label>
            <input
              type="text" className="text-input"
              placeholder="e.g. Grandma's Famous Chocolate Cake"
              value={form.title} onChange={e => setField('title', e.target.value)}
            />
          </div>

          <div className="form-group">
            <label>Description</label>
            <textarea
              className="text-input textarea"
              placeholder="Tell the story behind this recipe…"
              rows={3}
              value={form.description} onChange={e => setField('description', e.target.value)}
            />
          </div>

          <div className="form-group">
            <label>Cover Image URL</label>
            <input
              type="url" className="text-input"
              placeholder="https://example.com/image.jpg"
              value={form.imageUrl} onChange={e => setField('imageUrl', e.target.value)}
            />
            {form.imageUrl && (
              <img src={form.imageUrl} alt="Preview" className="img-preview"
                referrerPolicy="no-referrer"
                onError={(e) => (e.target as HTMLImageElement).style.display = 'none'} />
            )}
            <p className="input-hint">Paste any public image URL. Preview will appear above once the URL is valid.</p>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label>Prep Time (min)</label>
              <input type="number" className="text-input" min={0}
                value={form.prepTimeMinutes} onChange={e => setField('prepTimeMinutes', e.target.value)} />
            </div>
            <div className="form-group">
              <label>Cook Time (min)</label>
              <input type="number" className="text-input" min={0}
                value={form.cookTimeMinutes} onChange={e => setField('cookTimeMinutes', e.target.value)} />
            </div>
            <div className="form-group">
              <label>Servings</label>
              <input type="number" className="text-input" min={1}
                value={form.servings} onChange={e => setField('servings', e.target.value)} />
            </div>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label>Difficulty</label>
              <select className="select-input" value={form.difficulty} onChange={e => setField('difficulty', e.target.value)}>
                <option value="">Select…</option>
                {DIFFICULTIES.map(d => <option key={d} value={d}>{d}</option>)}
              </select>
            </div>
            <div className="form-group">
              <label>Category</label>
              <select className="select-input" value={form.categoryId} onChange={e => setField('categoryId', e.target.value)}>
                <option value="">Select…</option>
                {categories.map(c => <option key={c.id} value={c.id}>{c.iconEmoji} {c.name}</option>)}
              </select>
            </div>
          </div>

          <div className="form-group">
            <label>Tags</label>
            <div className="filter-chips">
              {tags.map(t => (
                <button type="button" key={t.id}
                  className={`chip ${selectedTags.includes(t.id) ? 'active' : ''}`}
                  onClick={() => toggleTag(t.id)}>
                  #{t.name}
                </button>
              ))}
            </div>
          </div>
        </section>

        {/* Ingredients */}
        <section className="form-section">
          <h2 className="form-section-title">Ingredients</h2>
          <div className="ingredient-form-list">
            {ingredients.map((ing, i) => (
              <div key={i} className="ingredient-row">
                <GripVertical size={16} className="drag-handle" />
                <input type="text" className="text-input" placeholder="Amount"
                  value={ing.amount} onChange={e => updateIngredient(i, 'amount', e.target.value)} style={{ maxWidth: 80 }} />
                <input type="text" className="text-input" placeholder="Unit"
                  value={ing.unit} onChange={e => updateIngredient(i, 'unit', e.target.value)} style={{ maxWidth: 80 }} />
                <input type="text" className="text-input flex-grow" placeholder="Ingredient name *"
                  value={ing.name} onChange={e => updateIngredient(i, 'name', e.target.value)} />
                {ingredients.length > 1 && (
                  <button type="button" className="icon-btn danger" onClick={() => removeIngredient(i)}>
                    <Trash2 size={15} />
                  </button>
                )}
              </div>
            ))}
          </div>
          <button type="button" className="btn-ghost btn-sm" onClick={addIngredient}>
            <Plus size={16} /> Add Ingredient
          </button>
        </section>

        {/* Steps */}
        <section className="form-section">
          <h2 className="form-section-title">Instructions</h2>
          <div className="step-form-list">
            {steps.map((step, i) => (
              <div key={i} className="step-form-row">
                <div className="step-num-badge">{i + 1}</div>
                <div className="step-form-content">
                  <textarea
                    className="text-input textarea"
                    placeholder={`Step ${i + 1}: Describe what to do…`}
                    rows={2}
                    value={step.instruction}
                    onChange={e => updateStep(i, 'instruction', e.target.value)}
                  />
                  <input type="url" className="text-input" placeholder="Step image URL (optional)"
                    value={step.imageUrl} onChange={e => updateStep(i, 'imageUrl', e.target.value)} />
                </div>
                {steps.length > 1 && (
                  <button type="button" className="icon-btn danger" onClick={() => removeStep(i)}>
                    <Trash2 size={15} />
                  </button>
                )}
              </div>
            ))}
          </div>
          <button type="button" className="btn-ghost btn-sm" onClick={addStep}>
            <Plus size={16} /> Add Step
          </button>
        </section>

        {/* Publish */}
        <section className="form-section form-actions">
          <label className="toggle-label">
            <input type="checkbox" checked={form.isPublished}
              onChange={e => setField('isPublished', e.target.checked)} />
            <span>Publish immediately</span>
          </label>
          <button type="submit" className="btn-primary btn-lg" disabled={loading}>
            {loading ? 'Publishing…' : '🚀 Publish Recipe'}
          </button>
        </section>
      </form>
    </div>
  );
}
