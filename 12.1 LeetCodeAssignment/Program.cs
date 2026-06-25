using System;
namespace _12._1_LeetCodeAssignment
{
    // This class represents one node in a singly linked list.
    public class ListNode
    {
        public int val;
        public ListNode next;

        // Constructor to create a new node.
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    public class Program
    {
        public static void Main()
        {
            // ----------------------------
            // Problem 1: Ransom Note Tests
            // ----------------------------
            Console.WriteLine("Problem 1: Ransom Note");

            Console.WriteLine(CanConstruct("a", "b"));     // Expected: False
            Console.WriteLine(CanConstruct("aa", "ab"));   // Expected: False
            Console.WriteLine(CanConstruct("aa", "aab"));  // Expected: True

            Console.WriteLine();

            // -------------------------------------
            // Problem 2: Palindrome Linked List Tests
            // -------------------------------------
            Console.WriteLine("Problem 2: Palindrome Linked List");

            ListNode list1 = BuildList(new int[] { 1, 2, 2, 1 });
            ListNode list2 = BuildList(new int[] { 1, 2 });

            Console.WriteLine(IsPalindrome(list1)); // Expected: True
            Console.WriteLine(IsPalindrome(list2)); // Expected: False
        }

        public static bool CanConstruct(string ransomNote, string magazine)
        {
            // Create an array to count letters from 'a' to 'z'.
            int[] letterCount = new int[26];

            // Count each character in the magazine string.
            foreach (char c in magazine)
            {
                letterCount[c - 'a']++;
            }

            // Check if each character in ransomNote is available.
            foreach (char c in ransomNote)
            {
                letterCount[c - 'a']--;

                // If count becomes negative, magazine does not have enough letters.
                if (letterCount[c - 'a'] < 0)
                {
                    return false;
                }
            }

            // If all letters were available, return true.
            return true;
        }

        public static bool IsPalindrome(ListNode head)
        {
            // If the list is empty or has only one node, it is a palindrome.
            if (head == null || head.next == null)
            {
                return true;
            }

            // Use slow and fast pointers to find the middle of the list.
            ListNode slow = head;
            ListNode fast = head;

            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }

            // If the list has an odd number of nodes, skip the middle node.
            if (fast != null)
            {
                slow = slow.next;
            }

            // Reverse the second half of the linked list.
            ListNode prev = null;

            while (slow != null)
            {
                ListNode nextTemp = slow.next;
                slow.next = prev;
                prev = slow;
                slow = nextTemp;
            }

            // Compare the first half of the list with the reversed second half.
            ListNode left = head;
            ListNode right = prev;

            while (right != null)
            {
                if (left.val != right.val)
                {
                    return false;
                }

                left = left.next;
                right = right.next;
            }

            // If all matching nodes are equal, it is a palindrome.
            return true;
        }

        public static ListNode BuildList(int[] values)
        {
            // If the array is empty, return null.
            if (values.Length == 0)
            {
                return null;
            }

            // Create the first node.
            ListNode head = new ListNode(values[0]);
            ListNode current = head;

            // Add the rest of the values to the linked list.
            for (int i = 1; i < values.Length; i++)
            {
                current.next = new ListNode(values[i]);
                current = current.next;
            }

            return head;
        }
    }

}
