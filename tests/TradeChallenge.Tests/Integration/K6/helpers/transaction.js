import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = 'http://api:80';

export function createTransaction(accountId, amount, type) {
  const payload = JSON.stringify({ AccountId: accountId, Amount: amount, Type: type });
  const headers = { 'Content-Type': 'application/json' };
  let res = http.post(`${BASE_URL}/transactions`, payload, { headers });

  check(res, { 'transaction created': (r) => r.status === 200 });
  return JSON.parse(res.body).transactionId;
}