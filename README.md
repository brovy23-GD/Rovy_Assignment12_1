![Assignment 12.1 Banner](assets/banner.svg)

# 🚀 Assignment 12.1 — Algorithms & Data Structures

![Language](https://img.shields.io/badge/Language-C%23-178600?style=for-the-badge)
![Framework](https://img.shields.io/badge/.NET-8.0-purple?style=for-the-badge)
![Algorithms](https://img.shields.io/badge/Algorithms-LeetCode-blue?style=for-the-badge)
![Data Structures](https://img.shields.io/badge/Data%20Structures-Hashing%20%26%20Linked%20Lists-green?style=for-the-badge)

---

## 📖 Executive Summary

Assignment 12.1 demonstrates two classic software engineering interview problems using C# and .NET 8.

This project focuses on frequency counting, in‑place linked list manipulation, two‑pointer techniques, Big‑O analysis, and whiteboard‑style technical explanation.

---

## 🎯 Problems Solved

| # | Problem | Category | Time | Space |
|---|---------|----------|------|-------|
| 1 | Ransom Note | Hashing / Frequency Counting | **O(n)** | **O(1)** |
| 2 | Palindrome Linked List | Linked Lists / Two Pointers | **O(n)** | **O(1)** |

---

## 🏗 Project Architecture

```mermaid
flowchart TD
    A[Program Starts] --> B[Run Ransom Note Tests]
    B --> C[Count Magazine Letters]
    C --> D[Subtract Note Letters]
    D --> E[Print True/False]
    E --> F[Build Linked Lists]
    F --> G[Run Palindrome Tests]
    G --> H[Find Middle, Reverse, Compare]
    H --> I[Print True/False]
    I --> J[Program Ends]
```

---

## 📂 Project Structure

```text
12.1_LeetCodeAssignment
│
└── Program.cs
    ├── ListNode
    ├── CanConstruct()
    ├── IsPalindrome()
    └── BuildList()
```

---

# 📝 Problem 1 — Ransom Note
**LeetCode #383**

---

## 🧑‍🏫 Whiteboard Walkthrough

![Ransom Note Whiteboard](assets/ransom_note_whiteboard.svg)

```text
note = "aa"   magazine = "aab"

Count magazine:  a=2  b=1
Subtract note:   a: 2 -> 1 -> 0   (never below 0)

Result: true
```

---

## 🧠 Logic

Build a count of every letter available in the magazine, then spend those letters on the note. If you ever run out of a letter, the note can't be built.

```text
1. Count each letter in magazine into a size-26 array
2. For each letter in note, decrement its count
3. If any count drops below 0, return false
4. Otherwise return true
```

---

## 🔁 Flowchart

```mermaid
flowchart TD
    A[Start] --> B[count = int array of 26 zeros]
    B --> C{More magazine letters?}
    C -->|Yes| D["count[c - 'a']++"]
    D --> C
    C -->|No| E{More note letters?}
    E -->|Yes| F["count[c - 'a']--"]
    F --> G{"count[c - 'a'] < 0?"}
    G -->|Yes| H[Return false]
    G -->|No| E
    E -->|No| I[Return true]
```

---

## 🧪 Dry Run

note = `"aa"`, magazine = `"aab"`

| Step | Action | count[a] | count[b] | Result |
|------|--------|---------:|---------:|--------|
| 1 | count magazine | 2 | 1 | — |
| 2 | note 'a' (a--) | 1 | 1 | ok |
| 3 | note 'a' (a--) | 0 | 1 | ok |
| 4 | end of note | 0 | 1 | **true** |

---

## 🧾 Pseudocode

```text
CREATE count array of size 26 (all zeros)

FOR each char c in magazine
    count[c - 'a'] = count[c - 'a'] + 1

FOR each char c in ransomNote
    count[c - 'a'] = count[c - 'a'] - 1
    IF count[c - 'a'] < 0
        RETURN false

RETURN true
```

---

## ✅ C# Method

```csharp
public static bool CanConstruct(string ransomNote, string magazine)
{
    int[] letterCount = new int[26];

    foreach (char c in magazine)
        letterCount[c - 'a']++;

    foreach (char c in ransomNote)
    {
        letterCount[c - 'a']--;
        if (letterCount[c - 'a'] < 0)
            return false;
    }

    return true;
}
```

---

## ⏱ Complexity

| Metric | Complexity |
|--------|------------|
| Time | **O(n)** |
| Space | **O(1)** (fixed 26‑slot array) |

---

# 🔄 Problem 2 — Palindrome Linked List
**LeetCode #234**

---

## 🧑‍🏫 Whiteboard Walkthrough

![Palindrome Whiteboard](assets/palindrome_whiteboard.svg)

```text
[1, 2, 2, 1]  ->  true
[1, 2]        ->  false
```

---

## 🧠 Logic

A linked list only walks forward, so to check it backward we reverse the back half in place and compare the two halves moving inward. Three phases, no extra array.

```text
Phase 1: slow/fast pointers find the middle
Phase 2: reverse the back half (3-pointer reverse)
Phase 3: compare front half vs reversed back half
```

---

## 🔁 Flowchart

```mermaid
flowchart TD
    A[Start] --> B{head null or single node?}
    B -->|Yes| C[Return true]
    B -->|No| D[slow = fast = head]
    D --> E{"fast != null and fast.next != null?"}
    E -->|Yes| F[slow = slow.next, fast = fast.next.next]
    F --> E
    E -->|No| G[Reverse from slow into prev]
    G --> H[left = head, right = prev]
    H --> I{right != null?}
    I -->|Yes| J{"left.val == right.val?"}
    J -->|No| K[Return false]
    J -->|Yes| L[left = left.next, right = right.next]
    L --> I
    I -->|No| M[Return true]
```

---

## 🧪 Dry Run

`[1, 2, 2, 1]`

| Phase | State |
|-------|-------|
| 1 — find middle | slow lands at 3rd node (back half = `2 -> 1`) |
| 2 — reverse back | back half becomes `1 -> 2` |
| 3 — compare | left `1,2` vs right `1,2` → all match |
| Result | **true** |

---

## 🧾 Pseudocode

```text
IF head is null OR head.next is null
    RETURN true

slow = head, fast = head
WHILE fast != null AND fast.next != null
    slow = slow.next
    fast = fast.next.next

IF fast != null            (odd length: skip middle)
    slow = slow.next

prev = null
WHILE slow != null
    nextTemp = slow.next
    slow.next = prev
    prev = slow
    slow = nextTemp

left = head, right = prev
WHILE right != null
    IF left.val != right.val
        RETURN false
    left = left.next
    right = right.next

RETURN true
```

---

## ✅ C# Method

```csharp
public static bool IsPalindrome(ListNode head)
{
    if (head == null || head.next == null)
        return true;

    ListNode slow = head;
    ListNode fast = head;
    while (fast != null && fast.next != null)
    {
        slow = slow.next;
        fast = fast.next.next;
    }

    if (fast != null)        // odd length: skip the middle node
        slow = slow.next;

    ListNode prev = null;
    while (slow != null)
    {
        ListNode nextTemp = slow.next;
        slow.next = prev;
        prev = slow;
        slow = nextTemp;
    }

    ListNode left = head;
    ListNode right = prev;
    while (right != null)
    {
        if (left.val != right.val)
            return false;
        left = left.next;
        right = right.next;
    }

    return true;
}
```

---

## ⏱ Complexity

| Metric | Complexity |
|--------|------------|
| Time | **O(n)** |
| Space | **O(1)** |

---

# 🧩 Class Diagram

```mermaid
classDiagram
    class Program {
        +Main()
        +CanConstruct(string, string) bool
        +IsPalindrome(ListNode) bool
        +BuildList(int[]) ListNode
    }

    class ListNode {
        +int val
        +ListNode next
    }

    Program --> ListNode
```

---

# 📊 Complexity Comparison

```mermaid
graph LR
    A[Ransom Note] --> B["Time O(n)"]
    A --> C["Space O(1)"]

    D[Palindrome Linked List] --> E["Time O(n)"]
    D --> F["Space O(1)"]
```

---

# ▶️ Sample Output

```text
Problem 1: Ransom Note
False
False
True

Problem 2: Palindrome Linked List
True
False
```

---

# 💻 Technologies Used

| Technology | Purpose |
|------------|---------|
| C# | Programming Language |
| .NET 8 | Target Framework |
| Console Application | Application Type |
| Arrays / Hashing | Ransom Note Counting |
| Linked Lists | Palindrome Check |
| Visual Studio | Development Environment |

---

# 🧠 Key Concepts Demonstrated

- Frequency Counting
- Hashing with Fixed Arrays
- Linked Lists
- Slow / Fast Pointers
- In‑Place Reversal
- Two‑Pointer Comparison
- Big‑O Analysis
- Clean C# Code
- Interview‑Style Problem Solving

---

# 👨‍💼 Author

**Robert (Bobby) Rovy**  
- 🇺🇸 U.S. Army Veteran  
- Microsoft Software & Systems Academy  
- AZ‑104 Certified  
- Aspiring Software Engineer
