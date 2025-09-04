using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

public class Program
{
    public static void Main(string[] args)
    {
        //string[] str = { "flower", "flow", "flight" };
        //string y = LongestCommonPrefix(str);
        //Console.Write("Enter : ");
        //string s = Console.ReadLine() ?? "";
        //int n = LengthOfLongestSubstring(s);
        //int[] nums1 = { 5, 7, 8, 11 };
        //int[] nums2 = { 4, 8, 12, 14 };
        //double n = FindMedianSortedArrays(nums1, nums2);
        //int n = Reverse(-2147483648);
        //int n = MyAtoi("-91283472332");
        //string n = LongestPalindrome("babad");
        //bool n = WordPattern("abba", "fish whoops helloworld fish");
        //char[] n = ReverseString(new char[] { 'H', 'a', 'n', 'n', 'a', 'h' });
        //string n = ReverseVowels("IceCreAm");
        //bool n = CanConstruct("abb", "abb");
        // foreach (char c in n)
        // {
        //     Console.Write(c);
        // }
        // TreeNode root = new TreeNode(1);
        // Build the tree
        // Construct the tree safely
        // TreeNode root = new TreeNode(10);
        // root.left = new TreeNode(5);
        // root.right = new TreeNode(20);

        // // Construct left branch to sum 100
        // root.left.left = new TreeNode(15);
        // root.left.left.right = new TreeNode(70);
        // int n = MaxDepth(root);
        // Example target sum
        //int targetSum = 100;
        // Call your method
        //bool n = HasPathSum(null, 0);
        string n = LongestPalindrome("babad");
        Console.WriteLine("Returned Value is : " + n);
    }

    public static string LongestPalindrome(string s) {
        if (s.Length <= 1) { return s; }

        string res = "";

        for (int i = 1; i < s.Length; i++)
        {
            int low = i;
            int high = i;

            while (s[low] == s[high])
            {
                low--;
                high++;

                if (low == -1 || high == s.Length)
                {
                    break;
                }
            }

            string palindrome = s.Substring(low+1, high - (low + 1));
            if (palindrome.Length > res.Length)
            {
                res = palindrome;
            }

            low = i - 1;
            high = i;

            while (s[low] == s[high])
            {
                low--;
                high++;

                if (low == -1 || high == s.Length)
                {
                    break;
                }
            }

            palindrome = s.Substring(low+1, high - (low + 1));
            if (palindrome.Length > res.Length)
            {
                res = palindrome;
            }
        }
        
        return res;
    }
    
    public static bool HasCycle(ListNode head) {
        if (head == null) { return false; }
        if (head.next == null) { return false; }

        ListNode slow = head;
        ListNode fast = head;

        while (slow != null && fast != null && fast.next != null) {
            slow = slow.next;
            fast = fast.next.next;

            if (slow == fast) {
                return true;
            }
        }

        return false;
    }

    public static bool HasPathSum(TreeNode root, int targetSum)
    {
        if (root == null) { return false; }

        Stack<TreeNode> levelNodes = new Stack<TreeNode>();
        Stack<int> levelValues = new Stack<int>();

        levelNodes.Push(root);
        levelValues.Push(root.val);

        while (levelNodes.Count != 0)
        {
            TreeNode tempNode = levelNodes.Pop();
            int tempVal = levelValues.Pop();

            if (tempNode.left == null && tempNode.right == null && tempVal == targetSum)
            {
                return true;
            }

            if (tempNode.right != null)
            {
                levelNodes.Push(tempNode.right);
                levelValues.Push(tempVal + tempNode.right.val);
            }

            if (tempNode.left != null)
            {
                levelNodes.Push(tempNode.left);
                levelValues.Push(tempVal + tempNode.left.val);
            }
        }

        return false;
    }

    public static int MaxDepth(TreeNode root)
    {
        Queue<TreeNode> que = new Queue<TreeNode>();

        que.Enqueue(root);
        int numberOfLevels = -1;

        while (true)
        {
            int countAtThisLevel = que.Count;
            if (countAtThisLevel == 0) { return numberOfLevels; }

            while (countAtThisLevel > 0)
            {
                TreeNode element = que.Dequeue();

                if (element.left != null) { que.Enqueue(element.left); }
                if (element.right != null) { que.Enqueue(element.right); }

                countAtThisLevel--;
            }

            numberOfLevels++;
        }
    }

    public static bool CanConstruct(string ransomNote, string magazine)
    {
        if (ransomNote.Length == 1 && magazine.Length == 1)
        {
            return ransomNote[0] == magazine[0] ? true : false;
        }
        if (ransomNote.Length > magazine.Length) { return false; }
        string[] s = magazine.Select(c => c.ToString()).ToArray();
        int i = 0;
        for (; i < ransomNote.Length; i++)
        {
            for (int j = 0; j < s.Length; j++)
            {
                if (ransomNote[i].ToString() == s[j])
                {
                    s[j] = "";
                    j = 0;
                    break;
                }
            }
        }
        return (magazine.Length - string.Join("", s).Length) == ransomNote.Length;
    }

    public static string ReverseVowels(string s)
    {
        if (s.Length == 1) { return s; }
        char[] n = s.Select(c => c).ToArray();
        char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
        int i = 0;
        int j = s.Length - 1;
        char r = '\0';
        string temp = "";
        while (i < j)
        {
            if (i == j) { break; }
            temp = string.Join("", n);
            if (Array.Exists(vowels, c => c == n[i]) && Array.Exists(vowels, c => c == n[j]))
            {
                r = n[i];
                n[i] = n[j];
                n[j] = r;

                i++;
                j--;
            }
            else if (Array.Exists(vowels, c => c == n[i]))
            {
                j--;
                continue;
            }
            else if (Array.Exists(vowels, c => c == n[j]))
            {
                i++;
                continue;
            }
            else
            {
                i++;
                j--;
            }
        }
        return string.Join("", n);
    }

    public static char[] ReverseString(char[] s)
    {
        if (s.Length == 1) { return s; }
        int j = s.Length - 1;
        char n = '\0';
        for (int i = 0; i < s.Length; i++)
        {
            if (i == j) { break; }
            if (i > j) { break; }
            n = s[i];
            s[i] = s[j];
            s[j] = n;
            j--;
        }

        return s;
    }

    public static bool WordPattern(string pattern, string s)
    {
        string[] word = s.Split(" ");
        int i = 0;
        int j = 0;
        if (word.Length != pattern.Length) { return false; }
        else if (word.Length == 1) { return true; }
        while (i < pattern.Length - 1)
        {
            while (j < pattern.Length)
            {
                bool a = pattern[i] == pattern[j];
                bool b = word[i] == word[j];

                if (a == b)
                {
                    j++;
                    continue;
                }
                else
                {
                    return false;
                }
            }
            i++;
            j = 0;
        }

        return true;
    }

    public static string LongestPalindrome_left(string s)
    {
        bool[,] dp = new bool[s.Length, s.Length];

        int n = s.Length;
        int maxLenght = 1;
        int startIndex = 0;
        int j = 0;
        int lenght = 0;

        for (int i = 0; i <= n - 1; i++)
        {
            dp[i, i] = true;
        }

        for (int i = 0; i <= n - 2; i++)
        {
            if (s[i] == s[i + 1])
            {
                dp[i, i + 1] = true;
                maxLenght = 2;
                startIndex = i;
            }
        }

        for (int gap = 2; gap <= n - 1; gap++)
        {
            for (int i = 0; i <= n - gap - 1; i++)
            {
                j = i + gap;
                if (s[i] == s[j] && dp[i + 1, i] == true)
                {
                    dp[i, j] = true;
                    lenght = gap + 1;
                    if (lenght > maxLenght)
                    {
                        maxLenght = lenght;
                        startIndex = i;
                    }
                }
            }
        }

        return s.Substring(startIndex, startIndex + maxLenght - 1);
    }

    public static string LongestCommonPrefix(string[] strs)
    {
        if (strs.Length == 0) return "";

        List<string[]> stringList = new List<string[]>();

        foreach (string s in strs)
        {
            string[] a = s.Select(c => c.ToString()).ToArray();
            stringList.Add(a);
        }

        string n = "";
        int i = 0;
        bool set = true;
        string final = "";

        try
        {
            do
            {
                n = "";
                foreach (string[] x in stringList)
                {
                    if (i >= x.Length)  // Check array bounds
                    {
                        set = false;
                        break;
                    }

                    if (n == "")
                    {
                        n = x[i];
                    }
                    else if (n != x[i])
                    {
                        set = false;
                        break;
                    }
                }

                if (set && n != "")
                {
                    final += n;
                }
                i++;
            } while (set);
        }
        catch
        {
            // Handle any potential errors silently
        }

        return final;
    }

    public static int LengthOfLongestSubstring(string s)
    {
        if (String.IsNullOrEmpty(s)) { return 0; }
        if (s.Length == 1 || String.IsNullOrWhiteSpace(s)) { return 1; }

        int i = 0;
        int j = 1;
        int n = 0;
        string r = s[i].ToString();

        while (i < s.Length - 1 && j <= s.Length - 1)
        {
            if (!r.Contains(s[j]))
            {
                r += s[j];
                j++;
                n = n < (j - i) ? (j - i) : n;
            }
            else
            {
                n = n < (j - i) ? (j - i) : n;
                i++;
                j = i + 1;
                r = s[i].ToString();
                continue;
            }
        }

        return (i == 0 && s.Length > 1 && n == 0) ? r.Length : n;
    }

    public static double FindMedianSortedArrays(int[] nums1, int[] nums2)
    {
        int[] arr = new int[nums1.Length + nums2.Length];
        arr = nums1.Concat(nums2).ToArray();
        Array.Sort(arr);
        double n = 0;

        if (arr.Length % 2 == 0)
        {
            n = arr[(arr.Length / 2) - 1] + arr[arr.Length / 2];
            n /= 2;
        }
        else
        {
            n = (double)arr[(arr.Length - 1) / 2];
        }

        return n;
    }

    public static int Reverse(int x)
    {
        int y = x;
        int n = 0;
        long rev = 0;

        while (y != 0)
        {
            n = y % 10;
            rev = rev * 10 + n;
            y = (y - n) / 10;
        }

        if (rev > int.MaxValue || rev < int.MinValue) { return 0; }

        return (int)rev;
    }

    public static int MyAtoi(string s)
    {
        if (s == "") { return 0; }

        bool neg = s[0] == '-';
        int i = neg ? 1 : s[0] == '+' ? 1 : 0;
        long y = 0;

        for (; i < s.Length; i++)
        {
            if (s[i] == '-' && s[i - 1] == ' ') { neg = true; continue; }
            if (s[i] == '+' && s[i - 1] == ' ') { neg = false; continue; }

            if (char.IsDigit(s[i]))
            {
                y = (y * 10) + (s[i] - '0');
            }
            else if (s[i] == ' ')
            {
                if (i > 0 ? s[i - 1] == ' ' : true)
                    continue;
                else
                    break;
            }
            else
            {
                break;
            }
        }

        if (y > int.MaxValue) { y = int.MaxValue; }
        if (y < int.MinValue) { y = int.MinValue; }

        if (neg) { y = (y - y) - y; }

        return (int)y;
    }

}

 public class ListNode {
    public int val;
    public ListNode next;
    public ListNode(int x) {
        val = x;
        next = null;
    }
 }

public class TreeNode
{
    public int val;
    public TreeNode? left;
    public TreeNode? right;

    public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}