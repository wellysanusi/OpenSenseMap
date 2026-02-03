using Microsoft.Extensions.Caching.Memory;
using Services;

namespace OpenSenseMapTests
{
    public class InMemoryTokenStoreTests
    {
        private readonly InMemoryTokenStore _tokenStore;
        private readonly IMemoryCache _memoryCache;
        private readonly string _email;
        private readonly string _token;

        public InMemoryTokenStoreTests()
        {
            //Arrange
            _email = "wellysanusi@abc.com";
            _token = "token123";
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _tokenStore = new InMemoryTokenStore(_memoryCache);
        }

        [Fact]
        public async Task InMemoryTokenStore_StoreAndGetToken()
        {
            //Act
            await _tokenStore.StoreToken(_email, _token);
            var token = await _tokenStore.GetToken(_email);

            //Assert
            Assert.Equal(_token, token);
        }

        [Fact]
        public async Task InMemoryTokenStore_RemoveToken()
        {
            //Act
            await _tokenStore.StoreToken(_email, _token);
            await _tokenStore.RemoveToken(_email);
            var token = await _tokenStore.GetToken(_email);

            //Assert
            Assert.Null(token);
        }
    }
}
