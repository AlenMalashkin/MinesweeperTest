namespace Project.Code.Infrastructure.Services
{
    public sealed class ServiceLocator
    {
        public static ServiceLocator Container => _instance ??= new ServiceLocator();
        
        private static ServiceLocator _instance;

        public void RegisterSingle<TService>(TService implementation) where TService : IService
        {
            ServiceInstance<TService>.Instance = implementation;
        }

        public TService Resolve<TService>() where TService : IService
        {
            return ServiceInstance<TService>.Instance;
        }

        private static class ServiceInstance<TService> where TService : IService
        {
            public static TService Instance;
        }
    }
}