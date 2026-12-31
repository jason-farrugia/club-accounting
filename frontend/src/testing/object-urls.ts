/** jsdom has no object URLs: stands in for them and records what was released. */
export function stubObjectUrls(): { revoked: string[]; restore: () => void } {
  const { createObjectURL, revokeObjectURL } = URL;
  const revoked: string[] = [];
  let count = 0;
  URL.createObjectURL = () => `blob:test/${++count}`;
  URL.revokeObjectURL = (url: string) => void revoked.push(url);
  return {
    revoked,
    restore: () => Object.assign(URL, { createObjectURL, revokeObjectURL }),
  };
}
