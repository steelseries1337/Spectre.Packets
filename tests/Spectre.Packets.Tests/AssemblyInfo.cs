using Xunit;

// PacketRegistry is shared by the whole process, and some tests change what is registered in it.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
