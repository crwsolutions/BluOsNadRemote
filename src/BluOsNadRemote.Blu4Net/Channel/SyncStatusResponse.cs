using System;
using System.Collections.Generic;
using System.Xml;

namespace BluOsNadRemote.Blu4Net.Channel;

public sealed class SyncStatusResponse : ILongPollingResponse
{
    public string ETag { get; set; }

    public string ModelName;

    public string Name;

    public string Brand;

    public int Volume;

    public double Decibel;

    public string MAC;

    // Properties for when the player is in sync group
    public Slave[] Slave = new Slave[0];

    public Master Master;

    // Properties for when the player is part of a zone
    public bool IsZoneController;

    public string ZoneName;

    public string ZoneUngroupUrl;

    public ChannelMode? ChannelMode
    {
        get
        {
            if (string.IsNullOrEmpty(ChannelName))
            {
                return null;
            }

            if (Enum.TryParse<ChannelMode>(ChannelName, true, out var val))
            {
                return val;
            }

            return null;
        }
    }
    public string ChannelName;

    public ZoneSlave ZoneSlave;

    internal static SyncStatusResponse Read(XmlReader reader)
    {
        reader.ReadRoot("SyncStatus");
        var response = new SyncStatusResponse
        {
            ETag = reader.Attr("etag"),
            ModelName = reader.Attr("modelName"),
            Name = reader.Attr("name"),
            Brand = reader.Attr("brand"),
            Volume = reader.AttrInt("volume"),
            Decibel = reader.AttrDouble("db"),
            MAC = reader.Attr("mac"),
            IsZoneController = reader.AttrBool("zoneController"),
            ZoneName = reader.Attr("zone"),
            ZoneUngroupUrl = reader.Attr("zoneUngroup"),
            ChannelName = reader.Attr("channelName"),
        };

        var slaves = new List<Slave>();

        // Same handled-pattern as StatusResponse.Read: Skip() leaves the reader on the
        // node after the skipped element, so after a Skip() the loop must not Read() again.
        // Slave.Read/ZoneSlave.Read only read attributes and leave the reader on the start
        // element, so a non-self-closing <slave></slave> must be consumed here — otherwise
        // the loop would end on its EndElement and drop every remaining element.
        // (Master.Read consumes its text itself and needs no such handling.)
        var handled = false;
        while (true)
        {
            if (!handled)
            {
                if (!reader.Read())
                {
                    break;
                }
            }
            handled = false;

            if (reader.NodeType == XmlNodeType.EndElement)
            {
                break;
            }

            if (reader.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            if (reader.LocalName == "slave")
            {
                slaves.Add(BluOsNadRemote.Blu4Net.Channel.Slave.Read(reader));
                if (!reader.IsEmptyElement)
                {
                    reader.Skip();
                    handled = true;
                }
            }
            else if (reader.LocalName == "master")
            {
                response.Master = Master.Read(reader);
            }
            else if (reader.LocalName == "zoneSlave")
            {
                response.ZoneSlave = ZoneSlave.Read(reader);
                if (!reader.IsEmptyElement)
                {
                    reader.Skip();
                    handled = true;
                }
            }
            else
            {
                reader.Skip();
                handled = true;
            }
        }

        response.Slave = slaves.ToArray();
        return response;
    }

    public override string ToString()
    {
        return Name;
    }
}

public sealed class Master
{
    public int Port;

    public string Address;

    internal static Master Read(XmlReader reader)
    {
        var master = new Master
        {
            Port = reader.AttrInt("port"),
        };

        if (reader.IsEmptyElement)
        {
            return master;
        }

        master.Address = reader.ReadText();
        return master;
    }

    public override string ToString() => $"{Address}:{Port}";
}

public sealed class Slave
{
    public int Port;

    public string Address;

    internal static Slave Read(XmlReader reader)
    {
        return new Slave
        {
            Port = reader.AttrInt("port"),
            Address = reader.Attr("id"),
        };
    }

    public override string ToString() => $"{Address}:{Port}";
}

public sealed class ZoneSlave
{
    public string Address;

    public int Port;

    public bool IsZoneSlave;

    public ChannelMode? ChannelMode
    {
        get
        {
            if (string.IsNullOrEmpty(ChannelName))
            {
                return null;
            }

            if (Enum.TryParse<ChannelMode>(ChannelName, true, out var val))
            {
                return val;
            }

            return null;
        }
    }
    public string ChannelName;

    public string Name;

    public string Model;

    public string ModelName;

    internal static ZoneSlave Read(XmlReader reader)
    {
        return new ZoneSlave
        {
            Address = reader.Attr("id"),
            Port = reader.AttrInt("port"),
            IsZoneSlave = reader.AttrBool("zoneSlave"),
            ChannelName = reader.Attr("channelName"),
            Name = reader.Attr("name"),
            Model = reader.Attr("model"),
            ModelName = reader.Attr("modelName"),
        };
    }

    public override string ToString() => $"{Name} ({Address}:{Port})";
}
