import { render, screen, fireEvent } from '@testing-library/react';
import { describe, it, expect, vi } from 'vitest';
import StarRating from '../components/StarRating';

describe('StarRating', () => {
  it('renders 5 star buttons', () => {
    render(<StarRating value={0} />);
    const buttons = screen.getAllByRole('button');
    expect(buttons).toHaveLength(5);
  });

  it('calls onChange when a star is clicked', () => {
    const onChange = vi.fn();
    render(<StarRating value={0} onChange={onChange} />);
    const buttons = screen.getAllByRole('button');
    fireEvent.click(buttons[2]); // click 3rd star
    expect(onChange).toHaveBeenCalledWith(3);
  });

  it('does not call onChange when readonly', () => {
    const onChange = vi.fn();
    render(<StarRating value={3} onChange={onChange} readonly />);
    const buttons = screen.getAllByRole('button');
    fireEvent.click(buttons[0]);
    expect(onChange).not.toHaveBeenCalled();
  });

  it('disables buttons when readonly', () => {
    render(<StarRating value={4} readonly />);
    const buttons = screen.getAllByRole('button');
    buttons.forEach(btn => expect(btn).toBeDisabled());
  });

  it('enables buttons when not readonly', () => {
    render(<StarRating value={2} onChange={() => {}} />);
    const buttons = screen.getAllByRole('button');
    buttons.forEach(btn => expect(btn).not.toBeDisabled());
  });
});
