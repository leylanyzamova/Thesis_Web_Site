import { Component, type ReactNode } from 'react';
import { ChefHat } from 'lucide-react';

interface Props { children: ReactNode; }
interface State { hasError: boolean; error?: Error; }

export default class ErrorBoundary extends Component<Props, State> {
  constructor(props: Props) {
    super(props);
    this.state = { hasError: false };
  }

  static getDerivedStateFromError(error: Error): State {
    return { hasError: true, error };
  }

  componentDidCatch(error: Error, info: React.ErrorInfo) {
    console.error('ErrorBoundary caught:', error, info);
  }

  render() {
    if (this.state.hasError) {
      return (
        <div className="error-boundary">
          <ChefHat size={48} className="icon-accent" />
          <h2>Something went wrong</h2>
          <p>An unexpected error occurred. Please try refreshing the page.</p>
          <button
            className="btn-primary btn-lg"
            onClick={() => {
              this.setState({ hasError: false, error: undefined });
              window.location.href = '/';
            }}
          >
            Go Home
          </button>
          {this.state.error && (
            <pre className="error-details">{this.state.error.message}</pre>
          )}
        </div>
      );
    }

    return this.props.children;
  }
}
