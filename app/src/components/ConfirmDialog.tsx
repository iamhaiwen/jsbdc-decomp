import { useEffect } from 'react';
import { useUi } from '../store/ui';

export function ConfirmDialog() {
  const confirm = useUi((state) => state.confirm);
  const closeConfirm = useUi((state) => state.closeConfirm);

  useEffect(() => {
    if (!confirm.open) return;
    const handleKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') closeConfirm(false);
    };
    window.addEventListener('keydown', handleKey);
    return () => window.removeEventListener('keydown', handleKey);
  }, [confirm.open, closeConfirm]);

  if (!confirm.open) return null;

  return (
    <div
      className="overlay"
      onPointerDown={(event) => {
        if (event.target === event.currentTarget) closeConfirm(false);
      }}
    >
      <div className="dialog" role="dialog" aria-modal="true" aria-label={confirm.title}>
        <h2 className="dialog__title">{confirm.title}</h2>
        <p className="dialog__message">{confirm.message}</p>
        <div className="dialog__actions">
          <button
            type="button"
            className="button button--ghost"
            onClick={() => closeConfirm(false)}
          >
            {confirm.cancelText ?? '取消'}
          </button>
          <button
            type="button"
            className={`button ${confirm.danger ? 'button--danger' : 'button--primary'}`}
            onClick={() => closeConfirm(true)}
          >
            {confirm.confirmText ?? '确认'}
          </button>
        </div>
      </div>
    </div>
  );
}
