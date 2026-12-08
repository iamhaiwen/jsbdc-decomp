export function EmptyState() {
  return (
    <div className="empty-state">
      <img
        src="/assets/congratulation.png"
        alt=""
        className="empty-state__image"
        draggable={false}
      />
      <h2 className="empty-state__title">无词可学，休息一下</h2>
      <p className="empty-state__text">当前词库已经学完，去成绩页看看成果吧。</p>
    </div>
  );
}
