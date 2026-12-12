using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace QuadWithKDTree
{
    public class QuadWithKDTree<T,TK> where T : QuadWithKDComparator<T,TK>
                             where TK: INumber<TK>
    {
        public QuadWithKDTree(RangeKey<TK> xRange, RangeKey<TK> yRange, int maxDepth)
        {
            Root = new QuadWithKDNode<T,TK>(xRange, yRange);
            MaxDepth = maxDepth;
        }
        public QuadWithKDNode<T,TK> Root { get; set; }
        public int MaxDepth { get; set; }
        public T Insert(T data)
        {

            if(!data.IsInRangeX(Root.XRange) ||  !data.IsInRangeY(Root.YRange))
            {

                throw new Exception("Data is out of bounds of the QuadWithKDTree.");
            }

            QuadWithKDNode<T,TK> node = Root;
            while (node.Depth <= MaxDepth)
            {
                if (node.Records.Count > 0 && node.Depth != MaxDepth)
                {
                    TK xMid = (node.XRange.Max - node.XRange.Min) / TK.CreateChecked(2);
                    TK yMid = (node.YRange.Max - node.YRange.Min) / TK.CreateChecked(2);
                    RangeKey<TK> xRange = new RangeKey<TK>(node.XRange.Min, node.XRange.Min + xMid);
                    RangeKey<TK> yRange = new RangeKey<TK>(node.YRange.Min, node.YRange.Min + yMid);
                    T nodeData = node.Records.First.Value;
                    if(nodeData.EqualTo(data))
                    {
                       node.Records.AddLast(data);
                       return data;
                    }

                    if (nodeData.IsInRangeX(xRange))
                    {
                        if (nodeData.IsInRangeY(yRange))
                        {
                            if (node.Children[0] == null)
                            {
                                node.Children[0] = new QuadWithKDNode<T, TK>(xRange, yRange, node.Depth + 1);
                                if (node.Depth + 1 == MaxDepth)
                                {
                                    if(node.Records.Count > 0)
                                    {
                                        foreach (T record in node.Records)
                                        {
                                            node.Children[0].RecordsTree.Insert(record);
                                        }
                                    }
                                }
                                else
                                    node.Children[0].Records = node.Records;
                            } else 
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                        else
                        {
                            if (node.Children[3] == null)
                            {
                                yRange = new RangeKey<TK>(node.YRange.Max - yMid, node.YRange.Max);
                                node.Children[3] = new QuadWithKDNode<T, TK>(xRange, yRange, node.Depth + 1);
                                if (node.Depth + 1 == MaxDepth)
                                {
                                     if(node.Records.Count > 0)
                                    {
                                        foreach (T record in node.Records)
                                        {
                                            node.Children[3].RecordsTree.Insert(record);
                                        }
                                    }

                                }
                                else
                                    node.Children[3].Records = node.Records;
                            }
                            else
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                    }
                    else
                    {
                        xRange = new RangeKey<TK>(node.XRange.Max - xMid, node.XRange.Max);
                        if (nodeData.IsInRangeY(yRange))
                        {
                            if (node.Children[1] == null)
                            {
                                node.Children[1] = new QuadWithKDNode<T, TK>(xRange, yRange, node.Depth + 1);
                                if (node.Depth + 1 == MaxDepth)
                                {
                                    if(node.Records.Count > 0)
                                    {
                                        foreach (T record in node.Records)
                                        {
                                            node.Children[1].RecordsTree.Insert(record);
                                        }
                                    }
                                }
                                else 
                                    node.Children[1].Records = node.Records;
                            }
                            else
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                        else
                        {
                            if (node.Children[2] == null)
                            {
                                yRange = new RangeKey<TK>(node.YRange.Max - yMid, node.YRange.Max);
                                node.Children[2] = new QuadWithKDNode<T, TK>(xRange, yRange, node.Depth + 1);
                                if (node.Depth + 1 == MaxDepth)
                                {
                                     if(node.Records.Count > 0)
                                    {
                                        foreach (T record in node.Records)
                                        {
                                            node.Children[2].RecordsTree.Insert(record);
                                        }
                                    }
                                }
                                else
                                    node.Children[2].Records = node.Records;
                            }
                            else
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                    }
                    node.Records = new LinkedList<T>();
                }
                else if (node.Depth == MaxDepth)
                {                    
                    node.RecordsTree.Insert(data);
                    return data;
                }

                TK xMidData = (node.XRange.Max - node.XRange.Min) / TK.CreateChecked(2);
                TK yMidData = (node.YRange.Max - node.YRange.Min) / TK.CreateChecked(2);
                RangeKey<TK> xRangeData = new RangeKey<TK>(node.XRange.Min, node.XRange.Min + xMidData);
                RangeKey<TK> yRangeData = new RangeKey<TK>(node.YRange.Min, node.YRange.Min + yMidData);

                if (data.IsInRangeX(xRangeData))
                {
                    if (data.IsInRangeY(yRangeData))
                    {
                        if (node.Children[0] == null)
                        {

                            node.Children[0] = new QuadWithKDNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
                            if (node.Depth +1  == MaxDepth)
                            {
                                node.Children[0].RecordsTree.Insert(data);
                                return data;
                            }
                            node.Children[0].Records.AddFirst(data);
                            return data;
                        }
                        else
                        {
                            node = node.Children[0];
                        }
                    }
                    else
                    {
                        if (node.Children[3] == null)
                        {
                            yRangeData = new RangeKey<TK>(node.YRange.Max - yMidData, node.YRange.Max);
                            node.Children[3] = new QuadWithKDNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
                            if (node.Depth + 1 == MaxDepth)
                            {
                                node.Children[3].RecordsTree.Insert(data);
                                return data;
                            }
                            node.Children[3].Records.AddFirst(data);
                            return data;
                        }
                        else
                        {
                            node = node.Children[3];
                        }
                    }
                }
                else
                {
                    xRangeData = new RangeKey<TK>(node.XRange.Max - xMidData, node.XRange.Max);
                    if (data.IsInRangeY(yRangeData))
                    {
                        if (node.Children[1] == null)
                        {
                            node.Children[1] = new QuadWithKDNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
                            if (node.Depth + 1 == MaxDepth)
                            {
                                node.Children[1].RecordsTree.Insert(data);
                                return data;
                            }
                            node.Children[1].Records.AddFirst(data);
                            return data;
                        }
                        else
                        {
                            node = node.Children[1];
                        }
                    }
                    else
                    {
                        if (node.Children[2] == null)
                        {
                            yRangeData = new RangeKey<TK>(node.YRange.Max - yMidData, node.YRange.Max);
                            node.Children[2] = new QuadWithKDNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
                            if (node.Depth + 1 == MaxDepth)
                            {
                                node.Children[2].RecordsTree.Insert(data);
                                return data;
                            }
                            node.Children[2].Records.AddFirst(data);
                            return data;
                        }
                        else
                        {
                            node = node.Children[2];
                        }
                    }
                }
            }

            return data;
        }

        public List<T> Find(T data)
        {
            return IntervalFind(data, data);
        }

        public List<T> GetAllItems()
        {
            List<T> result = new List<T>();
            Stack<QuadWithKDNode<T, TK>> stack = new Stack<QuadWithKDNode<T, TK>>();
            stack.Push(Root);

            while (stack.Count > 0)
            {
                QuadWithKDNode<T, TK> node = stack.Pop();
                if (node.Depth == MaxDepth)
                {
                    result.AddRange(node.RecordsTree.GetAllItems());
                }
                else if (node.Records != null)
                {
                    result.AddRange(node.Records);
                }

                foreach (QuadWithKDNode<T, TK>? child in node.Children)
                {
                    if (child != null)
                    {
                        stack.Push(child);
                    }
                }
            }

            return result;
        }

        public List<T> IntervalFind(T lowerBound, T upperBound)
        { 
            if(!lowerBound.IsInRangeX(Root.XRange) || !lowerBound.IsInRangeY(Root.YRange) || !upperBound.IsInRangeX(Root.XRange) || !upperBound.IsInRangeY(Root.YRange))
            {
                throw new Exception("Data is out of bounds of the QuadWithKDTree.");
            }
            List<T> list = new List<T>();
            QuadWithKDNode<T,TK> node = Root;
            Stack<QuadWithKDNode<T,TK>> potentionalList = new Stack<QuadWithKDNode<T,TK>>();
            while (true)
            {
                if(node.Depth == MaxDepth)
                {
                    list.AddRange(node.RecordsTree.IntervalFind(lowerBound, upperBound));
                } 
                else if (node.Records.Count > 0)
                {
                    foreach (T record in node.Records)
                    {
                        if (record.InQuadrant(lowerBound, upperBound))
                        {
                            list.Add(record);
                        }
                    }
                }

                foreach (QuadWithKDNode<T,TK>? child in node.Children)
                {
                    if (child != null && lowerBound.Intersects(upperBound, child.XRange, child.YRange))
                    {
                        potentionalList.Push(child);
                    }
                }
                if(potentionalList.Count == 0)
                {
                    break;
                }
                node = potentionalList.Pop();
                
            }
            return list;
        }
    }
}
