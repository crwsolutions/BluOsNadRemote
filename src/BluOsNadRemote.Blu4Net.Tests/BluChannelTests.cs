using BluOsNadRemote.Blu4Net.Channel;
using System.Globalization;
using Xunit;

namespace BluOsNadRemote.Blu4Net.Tests;

public class BluChannelTests
{
    private static readonly Uri Endpoint = new("http://192.168.1.100:11000/");

    [Fact]
    public void ResolveUri_RelativeUrl_CombinedWithEndpoint()
    {
        var channel = new BluChannel(Endpoint, CultureInfo.InvariantCulture);

        // Action/play URLs from /Status and /Browse are relative, e.g. the Tidal skip action.
        var uri = channel.ResolveUri("/Action?service=Tidal&skip=22563728");

        Assert.Equal("http://192.168.1.100:11000/Action?service=Tidal&skip=22563728", uri.ToString());
    }

    [Fact]
    public void ResolveUri_AbsoluteUrl_UsedAsIs()
    {
        var channel = new BluChannel(Endpoint, CultureInfo.InvariantCulture);

        var uri = channel.ResolveUri("http://other.host/path?a=1");

        Assert.Equal("http://other.host/path?a=1", uri.ToString());
    }
}
