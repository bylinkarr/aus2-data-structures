using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace KdTree
{
    public class KdTree<T> where T : IComparator<T>
    {
        public KdTree(int d)
        {
            if (d <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(d));
            }
            dimensions = d;
        }
        private int dimensions;

        public KdNode<T>? Root { get; set; }
        public T Insert(T data)
        {
            if (Root == null)
            {
                Root = new KdNode<T>(data, 0);
                return Root.Data;
            }
            KdNode<T>? node = Root;

            while (true)
            {
                int result = (node.Data.CompareTo(data, node.Depth % dimensions));
                if (result >= 0)
                {
                    if (node.Data.EqualTo(data))
                    {
                        node.Duplicates.Add(data);
                        return data;
                    }
                    if (node.LeftChild == null)
                    {
                        node.LeftChild = new KdNode<T>(data, node.Depth + 1);
                        node.LeftChild.Parent = node;
                        return data;
                    }
                    else
                    {
                        node = node.LeftChild;
                    }
                }
                else
                {
                    if (node.RightChild == null)
                    {
                        node.RightChild = new KdNode<T>(data, node.Depth + 1);
                        node.RightChild.Parent = node;
                        return data;
                    }
                    else
                    {
                        node = node.RightChild;
                    }
                }
            }

        }

        public List<T> Find(T data)
        {
            List<T> list = new List<T>();
            if (Root == null)
            {
                return list;
            }
            KdNode<T>? node = Root;
            while (true)
            {
                int result = node.Data.CompareTo(data, node.Depth % dimensions);
                if (result >= 0)
                {
                    if (node.Data.EqualTo(data))
                    {
                        list.Add(node.Data);
                        foreach (T itemData in node.Duplicates)
                        {
                            list.Add(itemData);
                        }
                    }
                    if (node.LeftChild != null)
                    {
                        node = node.LeftChild;
                    }
                    else
                        break;
                }
                else
                {
                    if (node.RightChild != null)
                    {
                        node = node.RightChild;
                    }
                    else
                        break;

                }
            }
            return list;
        }

        public List<T> IntervalFind(T lowerBound, T upperBound)
        {
            List<T> list = new List<T>();
            if (Root == null )
            {
                return list;
            }
            Stack<KdNode<T>> stack = new Stack<KdNode<T>>();
            stack.Push(Root);
            while (stack.Count > 0)
            {
                KdNode<T> actualNode = stack.Pop();
                if (actualNode.Data.InInterval(lowerBound, upperBound))
                {
                    list.Add(actualNode.Data);
                    foreach (T itemData in actualNode.Duplicates)
                    {
                        list.Add(itemData);
                    }
                }
                if (actualNode.LeftChild != null && actualNode.Data.CompareTo(lowerBound, actualNode.Depth % dimensions) >= 0)
                {
                    stack.Push(actualNode.LeftChild);
                }
                if (actualNode.RightChild != null && actualNode.Data.CompareTo(upperBound, actualNode.Depth % dimensions) < 0)
                {
                    stack.Push(actualNode.RightChild);
                }
            }
            return list;
        }

        public bool Delete(T data)
        {
            KdNode<T>? node = Root;
            while (node != null)
            {
                if (node.Data.EqualTo(data))
                {
                    if (node.Data.EqualTo(data, true))
                    {
                        if (node.Duplicates.Count > 0)
                        {
                            node.Data = node.Duplicates[node.Duplicates.Count - 1];
                            node.Duplicates.RemoveAt(node.Duplicates.Count - 1);
                            return true;
                        }
                        break;
                    }

                    for (int i = 0; i < node.Duplicates.Count; i++)
                    {
                        if (node.Duplicates[i].EqualTo(data, true))
                        {
                            node.Duplicates.RemoveAt(i);
                            return true;
                        }
                    }
                    return false;
                }

                int result = node.Data.CompareTo(data, node.Depth % dimensions);
                node = result >= 0 ? node.LeftChild : node.RightChild;
            }

            if (node == null)
            {
                return false;
            }

            while (node.LeftChild != null || node.RightChild != null)
            {
                // Equal split coordinates belong to the left branch. When only
                // a right branch exists, move it left and replace with its maximum.
                if (node.LeftChild == null)
                {
                    node.LeftChild = node.RightChild;
                    node.RightChild = null;
                }

                KdNode<T> replacement = FindMaximum(node.LeftChild!, node.Depth % dimensions);
                node.Data = replacement.Data;
                node.Duplicates = replacement.Duplicates;
                node = replacement;
            }

            if (node.Parent == null)
            {
                Root = null;
            }
            else if (node.Parent.LeftChild == node)
            {
                node.Parent.LeftChild = null;
            }
            else
            {
                node.Parent.RightChild = null;
            }
            return true;
        }

        private KdNode<T> FindMaximum(KdNode<T> root, int dimension)
        {
            KdNode<T> maximum = root;
            Stack<KdNode<T>> stack = new Stack<KdNode<T>>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                KdNode<T> node = stack.Pop();
                if (node.Data.CompareTo(maximum.Data, dimension) > 0)
                {
                    maximum = node;
                }

                if (node.Depth % dimensions != dimension && node.LeftChild != null)
                {
                    stack.Push(node.LeftChild);
                }
                if (node.RightChild != null)
                {
                    stack.Push(node.RightChild);
                }
            }
            return maximum;
        }

        public List<T> GetAllItems()
        {
            List<T> result = new List<T>();
            if (Root == null)
            {
                return result;
            }

            Stack<KdNode<T>> stack = new Stack<KdNode<T>>();
            stack.Push(Root);
            while (stack.Count > 0)
            {
                KdNode<T> node = stack.Pop();
                result.Add(node.Data);
                result.AddRange(node.Duplicates);

                if (node.LeftChild != null)
                {
                    stack.Push(node.LeftChild);
                }
                if (node.RightChild != null)
                {
                    stack.Push(node.RightChild);
                }
            }

            return result;
        }

        public int GetCount()
        {
            Stack<KdNode<T>> stack = new Stack<KdNode<T>>();
            KdNode<T> actualNode = Root;
            int count = 0;
            if (actualNode != null)
            {
                stack.Push(actualNode);

                while (stack.Count > 0)
                {
                    actualNode = stack.Pop();
                    count += actualNode.Duplicates.Count + 1;
                    if (actualNode.RightChild != null)
                    {
                        stack.Push(actualNode.RightChild);
                    }

                    if (actualNode.LeftChild != null)
                    {
                        stack.Push(actualNode.LeftChild);
                    }
                }
                return count;
            }
            else return 0;
        }
    }
}
