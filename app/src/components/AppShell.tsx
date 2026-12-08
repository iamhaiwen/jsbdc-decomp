import type { ReactNode } from 'react';
import { ConfirmDialog } from './ConfirmDialog';
import { ToastHost } from './ToastHost';

interface AppShellProps {
  children: ReactNode;
  footer?: ReactNode;
}

export function AppShell({ children, footer }: AppShellProps) {
  return (
    <div className="app-shell">
      <div className="app-main">{children}</div>
      {footer}
      <ToastHost />
      <ConfirmDialog />
    </div>
  );
}
