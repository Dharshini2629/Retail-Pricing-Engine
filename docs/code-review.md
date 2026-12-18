# Code Review Report

## Pull Request Details

- Repository: Retail-Pricing-Engine
- Pull Request: #2
- Feature Branch: feature/seasonal-discount
- Target Branch: main
- Review Status: Changes Requested

## Review Checklist

| Review Criteria | Result |
|---|---|
| Code correctness | Improvement required |
| Automated tests | Tests requested |
| Security | No immediate issue identified |
| Code readability | Acceptable |
| Maintainability | Improvement required |

## Review Findings

1. Add automated tests for amounts below ₹2,000, exactly ₹2,000 and above ₹2,000.
2. Add a test for negative purchase amounts.
3. Consider making the discount percentage configurable.
4. Consider making the minimum purchase amount configurable.

## Review Decision

Changes Requested.

The pull request was reviewed formally, and feedback was submitted to the contributor for improvements.

## Conclusion

The review helped identify missing test coverage and opportunities to improve configurability and maintainability.