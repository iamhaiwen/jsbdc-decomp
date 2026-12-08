/**
 * 原版使用 SHA1(english) 前两个字节相加得到 0..510 的排序值。
 * Web 端使用稳定的 FNV-1a 双字节值，保证同一个单词每次排序一致。
 */
export const stableOrderRandom = (english: string): number => {
  let hash = 0x811c9dc5;
  for (let index = 0; index < english.length; index += 1) {
    hash ^= english.charCodeAt(index);
    hash = Math.imul(hash, 0x01000193);
  }
  const value = hash >>> 0;
  return (value & 0xff) + ((value >>> 8) & 0xff);
};
