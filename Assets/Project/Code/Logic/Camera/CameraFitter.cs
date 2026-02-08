using Project.Code.Infrastructure.Configs;
using UnityEngine;

namespace Project.Code.Logic.Camera
{
    public class CameraFitter : ICameraFitter
    {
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

            float fieldWidth = width * _fieldConfig.CellSize;
            float fieldHeight = height * _fieldConfig.CellSize;

            var centerX = Vector3.zero.x + fieldWidth * 0.45f;
            var centerY = Vector3.zero.y + fieldHeight * 0.45f;

            var pos = mainCamera.transform.position;
            mainCamera.transform.position = new Vector3(centerX, centerY, pos.z);

            var aspect = mainCamera.aspect;

            var sizeByHeight = fieldHeight * 0.5f + 0.5f;
            var sizeByWidth = (fieldWidth * 0.5f + 0.5f) / aspect;

            mainCamera.orthographicSize = Mathf.Max(sizeByHeight, sizeByWidth);
        }
    }
}