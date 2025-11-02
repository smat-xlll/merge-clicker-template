using System;
using UnityEngine;

public delegate void PointsHandler(int score);

// Hi, thank you for buying

namespace SMAT.PointsSystem
{
    [Serializable]
    public class Points
    {
        public event PointsHandler onAmountChanged;
        public event PointsHandler onLoweringMinimum;
        public event PointsHandler onExceedMaximum;
        public event PointsHandler onMaxChanged;
        public event PointsHandler onMinChanged;

        [SerializeField] private int amount;
        [SerializeField] private int max;
        [SerializeField] private int min;

        public int Amount => amount;
        public int Max => max;
        public int Min => min;
        public bool IsFull => amount >= max;

        public Points(int amount = 0, int min = 0, int max = int.MaxValue)
        {
            if (min > max)
            {
                LogError("Minimum value cannot be greater than maximum.");
                throw new ArgumentException("Min cannot be greater than Max.");
            }

            this.amount = Mathf.Clamp(amount, min, max);
            this.min = min;
            this.max = max;

            Log($"Points initialized: amount={this.amount}, min={this.min}, max={this.max}");
        }

        public bool TryAdd(int score)
        {
            if (score <= 0)
            {
                LogWarning("TryAdd failed: score must be greater than zero.");
                return false;
            }

            if (amount >= max)
            {
                Log("TryAdd skipped: amount is already at or above max.");
                OnExceedMaximum(score);
                return false;
            }

            int availableSpace = max - amount;
            int toAdd = Mathf.Min(score, availableSpace);

            amount += toAdd;
            OnAmountChanged(amount);

            if (score > availableSpace)
            {
                int overflow = score - availableSpace;
                OnExceedMaximum(overflow);
                Log($"Score exceeded max by {overflow}. Max reached: {max}");
            }
            else
            {
                Log($"Added {toAdd} (requested {score}). New amount: {amount}");
            }

            return true;
        }


        public bool TrySubtract(int score)
        {
            if (score <= 0)
            {
                LogWarning("TrySubtract failed: score must be greater than zero.");
                return false;
            }

            int dif = amount - score;

            if (dif < 0)
            {
                Log($"TrySubtract failed: insufficient points. Attempted to subtract {score} from {amount}.");
                OnLowerMinimum(-dif);
                return false;
            }

            amount = dif;
            OnAmountChanged(amount);
            Log($"Subtracted {score}. New amount: {amount}");

            return true;
        }

        public bool TrySetMax(int newMax)
        {
            if (newMax <= min)
            {
                LogWarning($"TrySetMax failed: new max {newMax} is not greater than min {min}.");
                return false;
            }

            max = newMax;
            OnMaxChanged(newMax);
            Log($"Max set to {max}");
            return true;
        }

        public bool TrySetMin(int newMin)
        {
            if (newMin >= max)
            {
                LogWarning($"TrySetMin failed: new min {newMin} is not less than max {max}.");
                return false;
            }

            min = newMin;
            OnMinChanged(newMin);
            Log($"Min set to {min}");
            return true;
        }

        public void Set(int score)
        {
            if (score > max || score < min)
            {
                LogError($"Set failed: score {score} out of range ({min}-{max}).");
                throw new ArgumentOutOfRangeException(nameof(score), $"Score must be in range {min} to {max}.");
            }

            amount = score;
            OnAmountChanged(amount);
            Log($"Amount set directly to {amount}");
        }

        public void Add(int score)
        {
            if (score <= 0)
            {
                LogError("Add failed: score must be greater than zero.");
                throw new ArgumentException("Score must be greater than zero.", nameof(score));
            }

            amount += score;
            OnAmountChanged(amount);
            Log($"Added {score} (unsafe). New amount: {amount}");
        }

        public void Subtract(int score)
        {
            if (score <= 0)
            {
                LogError("Subtract failed: score must be greater than zero.");
                throw new ArgumentException("Score must be greater than zero.", nameof(score));
            }

            amount -= score;
            OnAmountChanged(amount);
            Log($"Subtracted {score} (unsafe). New amount: {amount}");
        }


        private void OnAmountChanged(int newScore) => onAmountChanged?.Invoke(newScore);
        private void OnMaxChanged(int newMax) => onMaxChanged?.Invoke(newMax);
        private void OnMinChanged(int newMin) => onMinChanged?.Invoke(newMin);
        private void OnLowerMinimum(int score) => onLoweringMinimum?.Invoke(score);
        private void OnExceedMaximum(int score) => onExceedMaximum?.Invoke(score);

        // Unified logging method
        private void Log(string message)
        {
            //Debug.Log($"[SMAT.POINTS] {message}");
        }

        private void LogWarning(string message)
        {
           // Debug.LogWarning($"[SMAT.POINTS] {message}");
        }

        private void LogError(string message)
        {
            //Debug.LogError($"[SMAT.POINTS] {message}");
        }
    }
}
