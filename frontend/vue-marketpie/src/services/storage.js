const prefix = "marketpie-";

/** Preserve the original demo storage keys during the Vue project migration. */
export function readStorage(key, fallback) {
  try {
    const value = JSON.parse(localStorage.getItem(prefix + key));
    if (value == null) return fallback;
    if (Array.isArray(fallback) && !Array.isArray(value)) return fallback;
    return value;
  } catch {
    return fallback;
  }
}

export function writeStorage(key, value) {
  try {
    localStorage.setItem(prefix + key, JSON.stringify(value));
    return true;
  } catch {
    return false;
  }
}
