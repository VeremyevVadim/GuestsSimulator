using System.Reflection;
using UnityEngine;

namespace Casino.Base
{
    public class View : MonoBehaviour
    {
        protected virtual void OnValidate()
        {
            CheckSerializedFields(this);
        }

        private void CheckSerializedFields(object targetObject)
        {
            var targetType = targetObject.GetType();
            var fields = targetType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            foreach (var field in fields)
            {
                if (field.IsPublic || field.GetCustomAttribute<SerializeField>() != null)
                {
                    var value = field.GetValue(targetObject);

                    if (value == null)
                    {
                        Debug.LogError($"Serialized field '{field.Name}' is null.");
                    }
                }
            }
        }
    }
}
