import { useUi } from '../store/ui';

export function ToastHost() {
  const toast = useUi((state) => state.toast);
  if (!toast) return null;

  return (
    <div
      key={toast.id}
      className={`toast toast--${toast.tone}`}
      role="status"
      aria-live="polite"
    >
      {toast.message}
    </div>
  );
}
