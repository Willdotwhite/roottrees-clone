using UnityEngine;
namespace Extensions
{
    public static class TransformExtensions
    {
        public static void DeleteAllChildren(this Transform transform, bool immediateHierarchyClear)
        {
            if (transform == null) return;

            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);

                if (immediateHierarchyClear)
                {
                    // Removes it from layout calculations and Find operations immediately
                    // without the heavy matrix recalculation of SetParent(null)
                    child.gameObject.SetActive(false);
                }

                if (Application.isPlaying)
                {
                    Object.Destroy(child.gameObject);
                }
                else
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }
        }
    }
}
