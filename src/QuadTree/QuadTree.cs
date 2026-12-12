using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace QuadTree
{
    public class QuadTree<T,TK> where T : QuadComparator<T,TK>
                             where TK: INumber<TK>
    {
        public QuadTree(RangeKey<TK> xRange, RangeKey<TK> yRange, int maxDepth)
        {
            Root = new QuadNode<T,TK>(xRange, yRange);
            MaxDepth = maxDepth;
        }
        public QuadNode<T,TK> Root { get; set; }
        public int MaxDepth { get; set; }
        public T Insert(T data)
        {

            if(!data.IsInRangeX(Root.XRange) ||  !data.IsInRangeY(Root.YRange))
            {

                throw new Exception("Data is out of bounds of the QuadTree.");
            }

            QuadNode<T,TK> node = Root;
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
                                node.Children[0] = new QuadNode<T,TK>(xRange, yRange, node.Depth + 1)
                                {
                                    Records = node.Records
                                };
                            } else 
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                        else
                        {
                            if (node.Children[3] == null)
                            {
                                yRange = new RangeKey<TK>(node.YRange.Max - yMid, node.YRange.Max);
                                node.Children[3] = new QuadNode<T,TK>(xRange, yRange, node.Depth + 1)
                                {
                                    Records = node.Records
                                };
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
                                node.Children[1] = new QuadNode<T,TK>(xRange, yRange,node.Depth + 1)
                                {
                                    Records = node.Records
                                };
                            }
                            else
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                        else
                        {
                            if (node.Children[2] == null)
                            {
                                yRange = new RangeKey<TK>(node.YRange.Max - yMid, node.YRange.Max);
                                node.Children[2] = new QuadNode<T,TK>(xRange, yRange,node.Depth + 1)
                                {
                                    Records = node.Records
                                };
                            }
                            else
                                throw new Exception("Unexpected condition: Child node already exists when inserting data.");

                        }
                    }
                    node.Records = new LinkedList<T>();
                }
                else if (node.Depth == MaxDepth)
                {
                    node.Records.AddLast(data);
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
                            node.Children[0] = new QuadNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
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
                            node.Children[3] = new QuadNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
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
                            node.Children[1] = new QuadNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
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
                            node.Children[2] = new QuadNode<T,TK>(xRangeData, yRangeData, node.Depth + 1);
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
            Stack<QuadNode<T, TK>> stack = new Stack<QuadNode<T, TK>>();
            stack.Push(Root);

            while (stack.Count > 0)
            {
                QuadNode<T, TK> node = stack.Pop();
                if (node.Records != null)
                {
                    result.AddRange(node.Records);
                }

                foreach (QuadNode<T, TK>? child in node.Children)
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
                throw new Exception("Data is out of bounds of the QuadTree.");
            }
            List<T> list = new List<T>();
            QuadNode<T,TK> node = Root;
            Stack<QuadNode<T,TK>> potentionalList = new Stack<QuadNode<T,TK>>();
            while (true)
            {
                if(node.Records.Count > 0)
                {
                    foreach (T record in node.Records)
                    {
                        if (record.InQuadrant(lowerBound, upperBound))
                        {
                            list.Add(record);
                        }
                    }
                }

                foreach (QuadNode<T,TK>? child in node.Children)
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
