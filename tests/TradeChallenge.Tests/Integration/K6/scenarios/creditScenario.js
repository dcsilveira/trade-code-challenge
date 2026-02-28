import { createAccount } from '../helpers/account.js';
import { createTransaction } from '../helpers/transaction.js';
import { pollAccountStatement } from '../helpers/statement.js';
import { check } from 'k6';

export function creditScenario() {
  let accountId = createAccount("Alice", 5000);
  let txCredit = createTransaction(accountId, 2000, "Credit");
  let creditFound = pollAccountStatement(accountId, txCredit);
  check(creditFound, { 'credit transaction appears': (v) => v === true });
}
