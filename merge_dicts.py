from copy import deepcopy

def merge_dicts_max(d1: dict[str, int], d2: dict[str, int]) -> dict[str, int]:
    merged = deepcopy(d1)
    for key, value in d2.items():
        if key in merged:
            merged[key] = max(merged[key], value)
        else:
            merged[key] = value
    return merged

# n - len(d1 dict)
# m - len(d2 dict)
# deep copy - iterate over all elements - O(n)
# iterate over d2 - O(m)
# lookups, updates - O(1)

# overall O(n+m)