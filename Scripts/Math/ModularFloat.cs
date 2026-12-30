using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class ModularFloat
{
    [SerializeField] float lastResult; public float Result => lastResult;
    public float baseValue = 1f;

    public Part_ModularFloat preMultiplyAdd = new();
    public Part_ModularFloat multipliers = new(){baseValue = 1f};
    public Part_ModularFloat postMultiplyAdd = new();
    public event EventHandler OnRecalculate;

    [ContextMenu("Calculate Result")]
    public float CalculateResult()
    {
        float newResult = baseValue + preMultiplyAdd.Result;

        newResult *= multipliers.Result;

        newResult += postMultiplyAdd.Result;

        lastResult = newResult;
        OnRecalculate?.Invoke(this, EventArgs.Empty);
        return lastResult;
    }

    public void Initialize()
    {
        preMultiplyAdd.CalculateResult();

        multipliers.multiplicative = true; 
        multipliers.CalculateResult();

        postMultiplyAdd.CalculateResult();
        CalculateResult();
    }

    public float AlterPreMultiAdd(float amount, object caller, bool add)
    {
        preMultiplyAdd.Alter(amount, caller, add);
        return CalculateResult();
    }

    public float AlterPostMultiAdd(float amount, object caller, bool add)
    {
        postMultiplyAdd.Alter(amount, caller, add);
        return CalculateResult();
    }

    public float AlterMultiplier(float amount, object caller, bool add)
    {
        multipliers.Alter(amount, caller, add);
        return CalculateResult();
    }

    public float AlterOfType(Type type, float amount, object caller, bool add)
    {
        switch (type)
        {
            case Type.postAdd:
            default:
            postMultiplyAdd.Alter(amount, caller, add);
            break;

            case Type.preAdd:
            preMultiplyAdd.Alter(amount, caller, add);
            break;

            case Type.modifier:
            multipliers.Alter(amount, caller, add);
            break;
        }

        return CalculateResult();
    }

    public void ClearInitialize()
    {
        preMultiplyAdd = new();
        multipliers = new(){baseValue = 1f};
        postMultiplyAdd = new();

        Initialize();
    }

    public enum Type
    {
        preAdd,
        modifier,
        postAdd
    }

    [System.Serializable]
    public class Part_ModularFloat
    {
        [SerializeField] float lastResult = 0f; public float Result => lastResult;
        public float baseValue = 0f;
        public bool multiplicative = false;
        public List<Element> elements = new();

        public float Alter(float _amount, object _caller, bool _add)
        {
            bool found = false;
            //attempt to add
            if(_add)
            {
                for (int i = 0; i < elements.Count; i++)
                {
                    found = elements[i].caller == _caller;
                    if(found)
                    {
                        elements[i].value = _amount;
                        break;
                    }
                }

                if(!found)
                {
                    elements.Add(new Element(){caller = _caller, value = _amount});
                }
            }
            //attempt to remove
            else
            {
                for (int i = 0; i < elements.Count; i++)
                {
                    found = elements[i].caller == _caller;
                    if(found)
                    {
                        elements.RemoveAt(i);
                        break;
                    }
                }
            }

            return CalculateResult();
        }

        public float CalculateResult()
        {
            float newResult = baseValue;
            foreach(Element el in elements)
            {
                if(multiplicative)
                {
                    newResult *= el.value;
                }
                else
                {
                    newResult += el.value;
                }
            }

            lastResult = newResult;
            return lastResult;
        }

        public class Element
        {
            public float value;
            public object caller;
        }
    }
}