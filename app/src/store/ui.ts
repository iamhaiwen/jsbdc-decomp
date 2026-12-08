import { create } from 'zustand';

export type ToastTone = 'default' | 'success' | 'error';

interface ToastState {
  id: number;
  message: string;
  tone: ToastTone;
}

export interface ConfirmOptions {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  danger?: boolean;
}

interface ConfirmState extends ConfirmOptions {
  open: boolean;
  resolve?: (value: boolean) => void;
}

interface UiStore {
  toast: ToastState | null;
  confirm: ConfirmState;
  showToast: (message: string, tone?: ToastTone) => void;
  hideToast: (id: number) => void;
  openConfirm: (options: ConfirmOptions, resolve: (value: boolean) => void) => void;
  closeConfirm: (value: boolean) => void;
}

let toastTimer: number | undefined;

const emptyConfirm: ConfirmState = {
  open: false,
  title: '',
  message: '',
};

export const useUi = create<UiStore>()((set, get) => ({
  toast: null,
  confirm: emptyConfirm,

  showToast: (message, tone = 'default') => {
    window.clearTimeout(toastTimer);
    const id = Date.now();
    set({ toast: { id, message, tone } });
    toastTimer = window.setTimeout(() => {
      if (get().toast?.id === id) set({ toast: null });
    }, 2600);
  },

  hideToast: (id) => {
    if (get().toast?.id === id) set({ toast: null });
  },

  openConfirm: (options, resolve) => {
    set({
      confirm: {
        ...options,
        open: true,
        resolve,
      },
    });
  },

  closeConfirm: (value) => {
    const { confirm } = get();
    confirm.resolve?.(value);
    set({ confirm: emptyConfirm });
  },
}));

export const showToast = (message: string, tone: ToastTone = 'default') =>
  useUi.getState().showToast(message, tone);

export const confirmDialog = (options: ConfirmOptions): Promise<boolean> =>
  new Promise((resolve) => {
    useUi.getState().openConfirm(options, resolve);
  });
