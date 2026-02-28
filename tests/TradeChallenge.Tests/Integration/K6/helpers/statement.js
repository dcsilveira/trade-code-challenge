import http from 'k6/http';
import { sleep } from 'k6';
import { Trend } from 'k6/metrics';

const BASE_URL = 'http://api:80';
export const end_to_end_latency = new Trend('end_to_end_latency');

export function pollAccountStatement(accountId, transactionId) {
  const start = Date.now();
  let found = false;
  let maxAttempts = 10;
  let attempt = 0;
  let result;

  while (!found && attempt < maxAttempts) {
    result = http.get(`${BASE_URL}/accountstatement/${accountId}`);
    if (result.status === 200) {
      const body = JSON.parse(result.body);
      if (body.Transactions?.some(t => t.Id === transactionId)) {
        found = true;
        break;
      }
    }
    sleep(1);
    attempt++;
  }

  const latency = Date.now() - start;
  end_to_end_latency.add(latency);

  return found;
}