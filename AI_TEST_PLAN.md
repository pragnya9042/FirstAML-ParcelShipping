# Test Plan (AI-Assisted) - First AML Parcel Shipping

This document summarises how I used AI assistance (Claude) specifically to
plan the test coverage for this submission, step by step, as required by
the brief. It focuses on test strategy and reasoning, not the production
code design itself.

## Overall approach

For each step, the pattern was: identify the new behaviour being
introduced, identify its boundaries (the values right at the edge of a
rule), and write a test for each boundary rather than just a single
"happy path" value. After each step, previous steps' tests were re-run to
confirm nothing regressed.

## Step 1: size-based pricing

- One test class per pricing rule (Small/Medium/Large/XL), each checking:
  the rule applies just under its threshold, the rule does *not* apply
  exactly at its threshold (since the brief's wording, "all dimensions <
  Xcm", is a strict inequality), and the flat cost is correct.
- A specific test for the "cheapest rule wins" behaviour: a small parcel
  technically satisfies the Small, Medium, and Large thresholds at once,
  so a dedicated test confirms the calculator picks Small (the cheapest),
  not just whichever rule happens to be checked first.
- Basic input validation tests (a parcel can't have a zero or negative
  dimension).

## Step 2: speedy shipping

- A test confirming an order with no speedy shipping selected has no
  additional charges (baseline/off case).
- A test confirming the speedy shipping surcharge is exactly equal to the
  parcels' total (so total + surcharge = double), rather than assuming the
  total simply gets multiplied by two internally.
- A specific test confirming individual parcel costs are identical whether
  or not speedy shipping is selected, since the brief calls this out
  explicitly as a requirement.

## Step 3: weight-based surcharges

- For each size rule, three cases: weight under the limit (no surcharge),
  weight exactly at the limit (still no surcharge, since the surcharge
  applies strictly *over* the limit), and weight over the limit (correct
  surcharge amount).
- Since adding a `Weight` property to `Parcel` changed its constructor,
  every existing test from Steps 1-2 needed a weight value added. Each was
  given a weight comfortably under that parcel's limit, specifically so
  the original Step 1/2 expected costs would stay unchanged - this was a
  deliberate check that Step 3 didn't silently alter earlier behaviour.

## Step 4: Heavy parcel type

- Tests on the Heavy rule directly: at the 50kg allowance (flat $50), and
  over it (correct $1/kg surcharge).
- A test confirming Heavy has no dimension restriction - it can apply to a
  parcel of any size.
- The most important test for this step: a parcel with small dimensions
  but a heavy weight, where Heavy's flat rate is cheaper than that size's
  rule plus its weight surcharge. This specifically tests that the
  "cheapest rule wins" design from Step 1 correctly extends to Heavy
  without needing any special-case logic.
- A regression test re-confirming a previously-tested Step 3 case (a small,
  moderately overweight parcel) still resolves to its size-based rule, not
  Heavy - to confirm Heavy doesn't accidentally win for cases where it
  shouldn't.

## What I'd add for Step 5, if implemented

Discount tests would need to cover: the "sort descending, group, cheapest
in group is free" logic for Small/Medium mania in isolation; the
interaction/overlap case between Mixed mania and the other two discounts
(the hardest part - see the main README for the design discussion); and a
direct test reproducing the brief's own worked example (6 medium parcels,
3x $8 and 3x $10, expecting $18 total saved) as a concrete correctness
check against the spec.
