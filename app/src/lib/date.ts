const pad = (value: number) => String(value).padStart(2, '0');

export const dateKey = (date = new Date()) =>
  `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;

export const previousDateKey = (date = new Date()) => {
  const copy = new Date(date);
  copy.setDate(copy.getDate() - 1);
  return dateKey(copy);
};

export const formatDateTime = (timestamp: number) =>
  new Date(timestamp).toLocaleString('zh-CN', {
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  });
