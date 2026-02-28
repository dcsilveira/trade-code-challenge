import { createAccount } from '../helpers/account.js';
import { createTransaction } from '../helpers/transaction.js';
import { pollAccountStatement } from '../helpers/statement.js';
import { check } from 'k6';

export function highDebitScenario() {
  let accountId = createAccount("Bob", 20000);
  let txHighDebit = createTransaction(accountId, 15000, "Debit");
  let highDebitFound = pollAccountStatement(accountId, txHighDebit);
  check(highDebitFound, { 'high debit not in statement': (v) => v === false });
}
