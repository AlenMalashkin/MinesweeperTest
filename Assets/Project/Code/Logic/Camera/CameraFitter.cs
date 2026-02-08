using Project.Code.Infrastructure.Configs;
using UnityEngine;

namespace Project.Code.Logic.Camera
{
    public class CameraFitter : ICameraFitter
    {
        private const float HalfFactor = 0.5f;
        private const float CenterFactor = 0.45f;
        private const float Padding = 0.5f;
        
        private readonly FieldConfig _fieldConfig;

        public CameraFitter(FieldConfig fieldConfig)
        {
            _fieldConfig = fieldConfig;
        }

        public void Fit()
        {
            var width = _fieldConfig.FieldWidth;
            var height = _fieldConfig.FieldHeight;
            
            var mainCamera = UnityEngine.Camera.main;
            mainCamera.orthographic = true;

            var fieldWidth = width * _fieldConfig.CellSize;
            var fieldHeight = height * _fieldConfig.CellSize;

            var centerX = Vector3.zero.x + fieldWidth * CenterFactor;
            var centerY = Vector3.zero.y + fieldHeight * CenterFactor;

            var pos = mainCamera.transform.position;
            mainCamera.transform.position = new Vector3(centerX, centerY, pos.z);

            var aspect = mainCamera.aspect;

            var sizeByHeight = fieldHeight * HalfFactor + Padding;
            var sizeByWidth = (fieldWidth * HalfFactor + Padding) / aspect;

            mainCamera.orthographicSize = Mathf.Max(sizeByHeight, sizeByWidth);
        }
    }
}