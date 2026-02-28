



export const options = {
  scenarios: {
    credit_case: {
      executor: 'per-vu-iterations',
      vus: 3,
      iterations: 1,
      exec: 'creditScenario',
    },
    high_debit_case: {
      executor: 'per-vu-iterations',
      vus: 3,
      iterations: 1,
      exec: 'highDebitScenario',
    },
    negative_debit_case: {
      executor: 'per-vu-iterations',
      vus: 3,
      iterations: 1,
      exec: 'negativeDebitScenario',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    'end_to_end_latency': ['avg<2000'],
  },
};

export {creditScenario} from './scenarios/creditScenario.js';
export {highDebitScenario} from './scenarios/highDebitScenario.js';
export {negativeDebitScenario} from './scenarios/negativeDebitScenario.js';