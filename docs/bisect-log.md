# Git Bisect Log

## Objective
Identify the commit that introduced an incorrect price calculation in the Retail Pricing Engine.

## Steps Performed

1. Started Git Bisect using `git bisect start`.
2. Marked the current commit as bad using `git bisect bad`.
3. Marked the known good commit `f92f71c` using `git bisect good f92f71c`.
4. Inspected the selected commit.
5. Confirmed that the price calculation used `0.80m` instead of the expected `0.90m`.
6. Marked the commit as bad.

## Result

**First Bad Commit:** `830bb45`

**Commit Message:** Introduce incorrect price calculation

**Identified Bug:** The pricing calculation applied an incorrect multiplier of 80%.

**Expected Calculation:** 90% of the original amount.

## Conclusion

Git Bisect successfully identified the first commit that introduced the pricing bug. The repository was restored to its branch using `git bisect reset`.