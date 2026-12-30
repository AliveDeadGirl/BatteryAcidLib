using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ExtensionMethods
{
    // Extensions regarding getting a random item from a range
    //
    //
    //
    public static float RandomValue(this Vector2 range)
    {
        return Random.Range(range.x, range.y);
    }

    public static int RandomValue(this Vector2Int range)
    {
        return Random.Range(range.x, range.y);
    }

    // Extensions for Lists to allow easier use
    //
    //
    //
    //

    public static T RandomItem<T>(this List<T> list)
    {
        if(list.Count == 0)
        {
            return default;
        }
        else
        {
            return list[Random.Range(0, list.Count)];
        }
    }

    public static List<T> RandomItems<T>(this List<T> list, int numberNeeded)
    {
        return RandomItems(list, numberNeeded, false);   
    }

    public static List<T> RandomItems<T>(this List<T> list, int numberNeeded, bool allowDuplicates)
    {
        List<T> returnedList = new();

        List<T> unusedItems = new(); unusedItems.AddRange(list);

        if(list.Count == 0)
        {
            return returnedList;
        }
        
        bool canFindItems = true;

        while(canFindItems)
        {
            T grabbedItem = unusedItems.RandomItem();
            returnedList.Add(grabbedItem);

            if(!allowDuplicates)
            {
                unusedItems.Remove(grabbedItem);
            }


            canFindItems = unusedItems.Count > 0 && returnedList.Count < numberNeeded;
        }

        return returnedList;
    }

    //code by azilvl on Unity Forums: https://discussions.unity.com/t/how-do-i-move-a-list-object-at-the-end-of-the-list-while-shifting-back-the-others/222338/2
    public static void Move<T>(this List<T> list, int oldIndex, int newIndex)
    {
        T item = list[oldIndex];
        list.RemoveAt(oldIndex);
        list.Insert(newIndex, item);
    }

    public static void Move<T>(this List<T> list, T subject, int newIndex)
    {
        if(!list.Contains(subject)){return;}

        list.Remove(subject);
        list.Insert(newIndex, subject);
    }

    public static void Swap<T>(this List<T> list, int first, int second)
    {
        T itemFirst = list[first];
        T itemSecond = list[second];

        Action_Swap(ref list, first, itemFirst, second, itemSecond);
    }

    static void Action_Swap<T>(ref List<T> list, int firstIndex, T firstItem, int secondIndex, T secondItem)
    {

        list.Remove(firstItem);
        list.Remove(secondItem);

        bool firstLower = firstIndex < secondIndex;
        for (int i = 0; i < 2; i++)
        {
            bool doFirst = (firstLower && i == 0) || (!firstLower && i == 1);
            T item = doFirst ? firstItem : secondItem;
            int index = doFirst ? firstIndex : secondIndex;

            list.Insert(index, item);
        }
    }

    // code by Ymrasu on the Unity Forum. Link here: https://discussions.unity.com/t/point-inside-mesh/220234/2
    //
    //
    //
    public static bool IsInCollider(this Vector3 point, Collider other)
	{
		if(other.ClosestPoint(point) == point) {
			return true;
		}
		
		return false;
	}
    //modified version of above code to allow for a list of colliders
    public static bool IsInColliders(this Vector3 point, List<Collider> other)
    {
        foreach (Collider coll in other)
        {
            if (coll.ClosestPoint(point) == point)
            {
                return true;
            }
        }

        return false;
    }

}