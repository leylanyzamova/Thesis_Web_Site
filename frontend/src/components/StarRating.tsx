import { useState } from 'react';
import { Star } from 'lucide-react';

interface Props {
  value: number;
  onChange?: (score: number) => void;
  readonly?: boolean;
  size?: number;
}

export default function StarRating({ value, onChange, readonly = false, size = 20 }: Props) {
  const [hovered, setHovered] = useState(0);

  return (
    <div className={`star-rating ${readonly ? 'readonly' : 'interactive'}`}>
      {[1, 2, 3, 4, 5].map(star => (
        <button
          key={star}
          type="button"
          disabled={readonly}
          onMouseEnter={() => !readonly && setHovered(star)}
          onMouseLeave={() => !readonly && setHovered(0)}
          onClick={() => !readonly && onChange?.(star)}
          className="star-btn"
        >
          <Star
            size={size}
            fill={(hovered || value) >= star ? 'currentColor' : 'none'}
            className={(hovered || value) >= star ? 'star-filled' : 'star-empty'}
          />
        </button>
      ))}
    </div>
  );
}
