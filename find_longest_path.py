def find_longest_string(strings: list[str]) -> str | None:
    if not strings:
        return None
    
    longest = strings[0]
    for s in strings:
        if len(s) > len(longest):
            longest = s
    return longest


# one pass through the list - O(n)
# len(s) is O(1)