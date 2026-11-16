import test from 'node:test';
import assert from 'node:assert/strict';
import { formatBeijingTime } from '../src/utils/date-time.ts';

test('converts explicit time zones to Beijing time across date boundaries', () => {
  assert.equal(formatBeijingTime('2026-11-16T20:00:00Z'), '2026-11-17 04:00:00');
  assert.equal(formatBeijingTime('2026-11-16T12:00:00-05:00'), '2026-11-17 01:00:00');
});
test('preserves historical Beijing wall times and handles missing values', () => {
  assert.equal(formatBeijingTime('2026-11-16T12:30:00'), '2026-11-16 12:30:00');
  assert.equal(formatBeijingTime('invalid'), '—');
  assert.equal(formatBeijingTime(null), '—');
});
