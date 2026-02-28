import { createAccount } from '../helpers/account.js';
import { createTransaction } from '../helpers/transaction.js';
import { pollAccountStatement } from '../helpers/statement.js';
import { check } from 'k6';

export function negativeDebitScenario() {
  let accountId = createAccount("Charlie", 1000);
  let txNegativeDebit = createTransaction(accountId, 2000, "Debit");
  let negativeDebitFound = pollAccountStatement(accountId, txNegativeDebit);
  check(negativeDebitFound, { 'negative debit not in statement': (v) => v === false });
}
