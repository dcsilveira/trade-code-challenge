import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = 'http://api:80';

export function createAccount(holderName, balance) {
  const payload = JSON.stringify({ HolderName: holderName, Balance: balance });
  const headers = { 'Content-Type': 'application/json' };
  let res = http.post(`${BASE_URL}/account`, payload, { headers });

  check(res, { 'account created': (r) => r.status === 200 });
  return JSON.parse(res.body).accountId;
}