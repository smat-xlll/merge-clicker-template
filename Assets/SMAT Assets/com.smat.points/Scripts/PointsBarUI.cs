using UnityEngine;
using UnityEngine.UI;

namespace SMAT.PointsSystem
{
#if UNITY_EDITOR
    using UnityEditor;

    [CustomEditor(typeof(PointsBarUI))]
    public class PointsBarEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            PointsBarUI ui = (PointsBarUI)target;

            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Don't forget to call Init(points)!", MessageType.Info);
            }
        }
    }
#endif

    [RequireComponent(typeof(Slider))]
    public class PointsBarUI : MonoBehaviour
    {
        protected Slider slider;
        protected Points points;

        private bool subscribed = false;

        private void Awake()
        {
            slider = GetComponent<Slider>();
        }

        public void Init(Points points)
        {
            Unsubscribe(); // if (isReinitializing)
            this.points = points;
            Subscribe();
            RefreshValues();
        }

        private void Subscribe()
        {
            if (subscribed == true) return;
            subscribed = true;

            points.onAmountChanged += RefreshAmount;
            points.onMinChanged += RefreshMin;
            points.onMaxChanged += RefreshMax;
        }
        private void Unsubscribe()
        {
            if (subscribed == false) return;
            subscribed = false;

            points.onAmountChanged -= RefreshAmount;
            points.onMinChanged -= RefreshMin;
            points.onMaxChanged -= RefreshMax;
        }


        private void OnEnable()
        {
            if (points != null)
            {
                Subscribe();
                RefreshValues();
            }
        }
        private void OnDisable()
        {
            if (points != null) Unsubscribe();
        }

        protected void RefreshValues()
        {
            if (!PointsValidate()) return;

            RefreshMin(points.Min);
            RefreshMax(points.Max);
            RefreshAmount(points.Amount);
        }

        protected bool PointsValidate()
        {
            if (points == null)
            {
                Debug.LogWarning($"{nameof(PointsBarUI)} is not initialized. Don't forget to call Init(points)!");
                return false;
            }
            return true;
        }

        public void RefreshMin(int amount) => slider.minValue = amount;
        public void RefreshMax(int amount) => slider.maxValue = amount;
        public void RefreshAmount(int amount) => slider.value = amount;
    }

}
