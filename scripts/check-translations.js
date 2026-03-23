#!/usr/bin/env node
/**
 * check-translations.js
 * Compares en.json and si.json translation files.
 * Fails (exit code 1) if any key present in en.json is missing from si.json.
 * Used in CI pipeline to enforce complete Sinhala translations.
 */

const fs = require('fs');
const path = require('path');

const I18N_PATH = path.join(__dirname, '..', 'frontend', 'src', 'assets', 'i18n');
const EN_PATH = path.join(I18N_PATH, 'en.json');
const SI_PATH = path.join(I18N_PATH, 'si.json');

function flattenKeys(obj, prefix = '') {
  return Object.keys(obj).reduce((keys, key) => {
    const fullKey = prefix ? `${prefix}.${key}` : key;
    if (typeof obj[key] === 'object' && obj[key] !== null && !Array.isArray(obj[key])) {
      return [...keys, ...flattenKeys(obj[key], fullKey)];
    }
    return [...keys, fullKey];
  }, []);
}

try {
  const en = JSON.parse(fs.readFileSync(EN_PATH, 'utf-8'));
  const si = JSON.parse(fs.readFileSync(SI_PATH, 'utf-8'));

  const enKeys = flattenKeys(en);
  const siKeys = new Set(flattenKeys(si));

  const missing = enKeys.filter(key => !siKeys.has(key));

  if (missing.length === 0) {
    console.log(`✓ Translation check passed: all ${enKeys.length} keys from en.json are present in si.json`);
    process.exit(0);
  } else {
    console.error(`✗ Translation check FAILED: ${missing.length} keys missing from si.json:`);
    missing.forEach(key => console.error(`  - ${key}`));
    process.exit(1);
  }
} catch (err) {
  console.error('✗ Translation check error:', err.message);
  process.exit(1);
}
