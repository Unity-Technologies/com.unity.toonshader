using System;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;

namespace Unity.ToonShader.EditorTests {

internal static class PackageUtility {

    internal static void FindInstalledPackageVersion(string packageName, Action<string> onVersionFound,
        Action onVersionNotFound)
    {
        ListRequest request = Client.List(offlineMode: false, includeIndirectDependencies: false);

        void OnUpdate() {
            if (!request.IsCompleted)
                return;

            UnityEditor.EditorApplication.update -= OnUpdate;
            if (request.Status != StatusCode.Success) {
                onVersionNotFound();
                return;
            }

            foreach (PackageInfo packageInfo in request.Result) {
                if (packageInfo.name != packageName)
                    continue;

                onVersionFound(packageInfo.version);
                return;
            }

            onVersionNotFound();
        }

        UnityEditor.EditorApplication.update += OnUpdate;
    }

}

} //end namespace
