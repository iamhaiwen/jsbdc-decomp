import { useEngine } from '../store/engine';

export function LoadingScreen() {
  const status = useEngine((state) => state.status);
  const message = useEngine((state) => state.loadMessage);
  const error = useEngine((state) => state.error);
  const init = useEngine((state) => state.init);

  const isError = status === 'error';

  return (
    <div className="loading-screen">
      <div className="loading-screen__glow" />
      <div className="loading-screen__content">
        <img
          src="/assets/Background.png"
          alt="极速背单词"
          className="loading-screen__logo"
          draggable={false}
        />
        {isError ? (
          <div className="loading-screen__error">
            <p className="loading-screen__message">加载失败</p>
            <p className="loading-screen__detail">{error}</p>
            <button type="button" className="button button--light" onClick={() => void init()}>
              重试
            </button>
          </div>
        ) : (
          <>
            <div className="loading-spinner" aria-hidden="true">
              <span />
            </div>
            <p className="loading-screen__message" aria-live="polite">
              {message}
            </p>
            <p className="loading-screen__hint">极速背单词 · Web 版</p>
          </>
        )}
      </div>
    </div>
  );
}
