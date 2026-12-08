import type { ReactNode } from 'react';
import { ChevronLeft } from 'lucide-react';

interface PageHeaderProps {
  title: string;
  subtitle?: string;
  back?: boolean;
  onBack?: () => void;
  right?: ReactNode;
}

export function PageHeader({ title, subtitle, back, onBack, right }: PageHeaderProps) {
  return (
    <header className="page-header">
      {back && (
        <button
          type="button"
          className="icon-button page-header__back"
          aria-label="返回"
          onClick={onBack}
        >
          <ChevronLeft size={26} />
        </button>
      )}
      <div className="page-header__text">
        <h1 className="page-header__title">{title}</h1>
        {subtitle && <p className="page-header__subtitle">{subtitle}</p>}
      </div>
      {right && <div className="page-header__right">{right}</div>}
    </header>
  );
}
