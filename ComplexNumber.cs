public class BinarySearchTree
{
    private class Node
    {
        public int Key;
        public Node Left, Right;
        public Node(int key) { Key = key; Left = Right = null; }
    }

    private Node root;

    // Конструкторы
    public BinarySearchTree() => root = null;
    public BinarySearchTree(int rootKey) => root = new Node(rootKey);
    public BinarySearchTree(BinarySearchTree other) // копирование
    {
        // рекурсивное копирование узлов
        root = Copy(other.root);
    }
    private Node Copy(Node node) { /* ... */ }

    // Деструктор (финализатор) — для демонстрации
    ~BinarySearchTree() => Clear(root);
    private void Clear(Node node) { /* рекурсивное освобождение, но в C# GC сам очистит */ }

    // Добавление узла
    public void Insert(int key) => root = InsertRec(root, key);
    private Node InsertRec(Node node, int key)
    {
        if (node == null) return new Node(key);
        if (key < node.Key) node.Left = InsertRec(node.Left, key);
        else if (key > node.Key) node.Right = InsertRec(node.Right, key);
        // если равны — не добавляем (или можно добавить, но обычно BST без дубликатов)
        return node;
    }

    // Удаление узла
    public void Remove(int key) => root = RemoveRec(root, key);
    private Node RemoveRec(Node node, int key)
    {
        if (node == null) return null;
        if (key < node.Key) node.Left = RemoveRec(node.Left, key);
        else if (key > node.Key) node.Right = RemoveRec(node.Right, key);
        else // нашли узел для удаления
        {
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;
            // два потомка: найти минимальный в правом поддереве
            Node minNode = FindMin(node.Right);
            node.Key = minNode.Key;
            node.Right = RemoveRec(node.Right, minNode.Key);
        }
        return node;
    }
    private Node FindMin(Node node) { /* ... */ }

    // Глубина дерева
    public int GetHeight() => GetHeightRec(root);
    private int GetHeightRec(Node node)
    {
        if (node == null) return 0;
        return 1 + Math.Max(GetHeightRec(node.Left), GetHeightRec(node.Right));
    }

    // Объединение двух деревьев (добавление всех узлов другого дерева)
    public void Merge(BinarySearchTree otherTree)
    {
        if (otherTree == null) return;
        MergeRec(otherTree.root);
    }
    private void MergeRec(Node node)
    {
        if (node == null) return;
        Insert(node.Key);
        MergeRec(node.Left);
        MergeRec(node.Right);
    }

    // Количество узлов на заданном уровне
    public int CountNodesAtLevel(int level) => CountNodesAtLevelRec(root, level);
    private int CountNodesAtLevelRec(Node node, int level)
    {
        if (node == null) return 0;
        if (level == 0) return 1;
        return CountNodesAtLevelRec(node.Left, level - 1) +
               CountNodesAtLevelRec(node.Right, level - 1);
    }

    // Подобие двух деревьев (структурное сравнение)
    public bool IsSimilar(BinarySearchTree other) => IsSimilarRec(root, other?.root);
    private bool IsSimilarRec(Node a, Node b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null) return false;
        return IsSimilarRec(a.Left, b.Left) && IsSimilarRec(a.Right, b.Right);
    }
}