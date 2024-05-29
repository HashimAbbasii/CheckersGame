using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TreeNode<T>
{
    [field: SerializeField]
    public T Value { get; set; }
    
    [field: SerializeField]
    public LinkedList<TreeNode<T>> Children { get; private set; }

    public TreeNode(T value)
    {
        Value = value;
        Children = new LinkedList<TreeNode<T>>();
    }

    public TreeNode<T> AddChild(T child)
    {
        TreeNode<T> childNode = new TreeNode<T>(child);
        Children.AddLast(childNode);
        return childNode;
    }

    public bool RemoveChild(TreeNode<T> child)
    {
        return Children.Remove(child);
    }
}