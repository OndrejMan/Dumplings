using NBitcoin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dumplings
{
    public static class Constants
    {
        /// <summary>
        /// January 09, 2015 Bitcointalk announcement - https://bitcointalk.org/index.php?topic=919116.msg10096718
        /// </summary>
        public const ulong FirstJoinMarketBlock = 336861;  // block significantly before first known JoinMarket tx from 2015-05-07

        /// <summary>
        /// Fee allowance for the max-input check of JoinMarket-like coinjoins:
        /// max(OtherCoinJoinMinFeeAllowance, equal output value * OtherCoinJoinFeeAllowancePerMille / 1000).
        /// </summary>
        public static readonly Money OtherCoinJoinMinFeeAllowance = Money.Coins(0.001m);

        public const long OtherCoinJoinFeeAllowancePerMille = 5; // 0.5 % of the denomination

        /// <summary>
        /// Minimum number of equal outputs of a JoinMarket-like coinjoin (taker + at least two makers).
        /// </summary>
        public const int OtherCoinJoinMinEqualOutputs = 3;

        /// <summary>
        /// Number of distinct already-detected JoinMarket-like coinjoins a structurally valid tx must spend from
        /// to be accepted even when it exceeds the max-input bound (e.g. a taker paying high fees).
        /// </summary>
        public const int OtherCoinJoinMinParentCoinJoins = 2;

        /// <summary>
        /// July 06, 2018 Twitter announcement - https://twitter.com/wasabiwallet/status/1537911130718228480
        /// </summary>
        public static ulong FirstWasabi2Block { get; private set; } = 741213;

        /// <summary>
        /// July 06, 2018 Reddit announcement - https://old.reddit.com/r/Bitcoin/comments/8wk63k/wasabi_privacy_focused_bitcoin_wallet_for_desktop/
        /// </summary>
        public static ulong FirstWasabiBlock { get; private set; } = 530500;

        /// <summary>
        /// June 17, 2019 Reddit announcement - https://old.reddit.com/r/Bitcoin/comments/c1niri/samourai_whirlpool_coinjoin_implementation_is_now/
        /// </summary>
        public static ulong FirstSamouraiBlock { get; private set; } = 570000;

        public static ulong FirstWasabiNoCoordAddressBlock { get; private set; } = 610000;

        /// <summary>
        /// 50 was the minimum input count at the beginning of Wasabi 2. (2022-2024) and with at least 10 equal outputs.. 
        /// Post-zkSNACKs coordinators are sometimes smaller
        /// </summary>
        public static int MinWW2Inputs { get; private set; } = 15;
        public const int MinWW2EqualOutputs = 10;

        /// <summary>
        /// Rules for a regtest chain, such as one exported by the CoinJoin emulator: its blocks start at height 0, so every
        /// protocol is detected from the first block on, Wasabi 1 by its shape rather than its old coordinator addresses.
        /// The emulator's coordinators run smaller rounds than mainnet, so the minimum Wasabi 2 input count can be lowered
        /// to the one the compared detector uses. Called once at startup, before any scan.
        /// </summary>
        public static void UseRegtestRules(int? minWw2Inputs)
        {
            if (minWw2Inputs is < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(minWw2Inputs), "The minimum Wasabi 2 input count must be positive");
            }
            FirstWasabi2Block = 0;
            FirstWasabiBlock = 0;
            FirstSamouraiBlock = 0;
            FirstWasabiNoCoordAddressBlock = 0;
            MinWW2Inputs = minWw2Inputs ?? MinWW2Inputs;
        }

        public static IEnumerable<Script> WasabiCoordScripts = new Script[]
        {
            BitcoinAddress.Create("bc1qs604c7jv6amk4cxqlnvuxv26hv3e48cds4m0ew", Network.Main).ScriptPubKey,
            BitcoinAddress.Create("bc1qa24tsgchvuxsaccp8vrnkfd85hrcpafg20kmjw", Network.Main).ScriptPubKey
        };

        public static Money ApproximateWasabiBaseDenomination = Money.Coins(0.1m);
        public static Money WasabiBaseDenominationPrecision = Money.Coins(0.02m);

        /// <summary>
        /// Number of inputs of a Wasabi 1 round from <see cref="FirstWasabiNoCoordAddressBlock"/> that must spend earlier
        /// Wasabi 1 coinjoins.
        /// </summary>
        public const int WasabiMinRemixInputs = 2;

        public static IEnumerable<Money> SamouraiPools = new Money[]
        {
            Money.Coins(0.001m), // Samourai pools
            Money.Coins(0.01m),  // Samourai pools
            Money.Coins(0.05m),  // Samourai pools
            Money.Coins(0.5m),   // Samourai pools
            Money.Coins(0.25m),  // Ashigaru pools  
            Money.Coins(0.025m)  // Ashigaru pools

        };

        /// <summary>
        /// Height of the first coinjoin of each Whirlpool pool, in satoshis. These are the funding transactions from which
        /// coinjoin-analysis seeds its pools (cj_consts.WHIRLPOOL_FUNDING_TXS). Before that height an equal-output transaction
        /// of the pool size cannot be a round of that pool: the Ashigaru pools started in 2025 (PETS 2026 paper, Sect. 2.1),
        /// yet 0.25 BTC look-alikes exist from 2021.
        /// </summary>
        public static readonly IReadOnlyDictionary<long, ulong> SamouraiPoolFirstBlocks = new Dictionary<long, ulong>
        {
            [Money.Coins(0.05m).Satoshi] = 572030,  // a554db794560458c102bab0af99773883df13bc66ad287c29610ad9bac138926, 2019-04-17
            [Money.Coins(0.01m).Satoshi] = 577445,  // 4c906f89…, a4259682…, c6c27bef…, 2019-05-23
            [Money.Coins(0.5m).Satoshi] = 588252,   // b42df707a3d876b24a22b0199e18dc39aba2eafa6dbeaaf9dd23d925bb379c59, 2019-08-02
            [Money.Coins(0.001m).Satoshi] = 673322, // ac9566a240a5e037471b1a58ea50206062c13e1a75c0c2de3f21c7053573330a, 2021-03-05
            [Money.Coins(0.025m).Satoshi] = 899205, // AshigaruSeedTxIds[0], 2025-05-31
            [Money.Coins(0.25m).Satoshi] = 899973,  // AshigaruSeedTxIds[1], 2025-06-06
        };

        /// <summary>Whether a Whirlpool round of this pool size can exist at this height.</summary>
        public static bool IsSamouraiPool(Money poolSize, ulong height)
            => SamouraiPoolFirstBlocks.TryGetValue(poolSize.Satoshi, out var firstBlock) && height >= firstBlock;

        /// <summary>
        /// Parents of detected Samourai coinjoins that look neither like a tx0 nor like a round; these three stopped
        /// pruned mainnet scans. A scan without txindex stores them by their id, see <see cref="Scanning.Tx0CandidateStore.IsStoredForLookup"/>.
        /// </summary>
        public static readonly IReadOnlySet<uint256> SamouraiParentsStoredById = new HashSet<uint256>
        {
            // Block 815008, parent of 4a49f53d…, which a wallet built like a round of the 0.5 BTC pool.
            uint256.Parse("22991a0798e7e2aadfeda8e05bf9735bce0e4d10dbbed785a41fca9eca00149b"),

            // Blocks 666317 and 665714, parents of f8d1354b…, equal outputs of 0.25 BTC four years before that pool.
            uint256.Parse("4096bd57e6282fc125fbe2ed6311801d213a77b4fed9394fca478eb8592d7c32"),
            uint256.Parse("8e329bc08fb043b069104631c355a5f96eaf7f6bd8f7e75fddb0f6a75865ae20")
        };

        public static readonly uint256[] AshigaruSeedTxIds = new[]
        {
            // 0.025 BTC pool genesis / very first mix
            uint256.Parse("737a867727db9a2c981ad622f2fa14b021ce8b1066a001e34fb793f8da833155"),

            // 0.25 BTC pool genesis / very first mix
            uint256.Parse("7784df1182ab86ee33577b75109bb0f7c5622b9fb91df24b65ab2ab01b27dffa")
        };

        /// <summary>
        /// Only these historical rounds are accepted without a pool-sized input. The tx0 lookup store also contains
        /// unrelated parents, so membership cannot establish that a round started a pool.
        /// The 11 transaction IDs come from
        /// <see href="https://github.com/crocs-muni/coinjoin-analysis/blob/b788741cdd7e508d73fba198b09082985e0f3ed8/src/cj_process/cj_consts.py#L12-L18">WHIRLPOOL_FUNDING_TXS in coinjoin-analysis</see>.
        /// </summary>
        internal static readonly IReadOnlySet<uint256> WhirlpoolSeedTxIds = new HashSet<uint256>(AshigaruSeedTxIds)
        {
            // 0.001 BTC
            uint256.Parse("ac9566a240a5e037471b1a58ea50206062c13e1a75c0c2de3f21c7053573330a"),
            // 0.01 BTC
            uint256.Parse("c6c27bef217583cca5f89de86e0cd7d8b546844f800da91d91a74039c3b40fba"),
            uint256.Parse("a42596825352055841949a8270eda6fb37566a8780b2aec6b49d8035955d060e"),
            uint256.Parse("4c906f897467c7ed8690576edfcaf8b1fb516d154ef6506a2c4cab2c48821728"),
            // 0.05 BTC
            uint256.Parse("a554db794560458c102bab0af99773883df13bc66ad287c29610ad9bac138926"),
            uint256.Parse("792c0bfde7f6bf023ff239660fb876315826a0a52fd32e78ea732057789b2be0"),
            uint256.Parse("94b0da89431d8bd74f1134d8152ed1c7c4f83375e63bc79f19cf293800a83f52"),
            uint256.Parse("e04e5a5932e8d42e4ef641c836c6d08d9f0fff58ab4527ca788485a3fceb2416"),
            // 0.5 BTC
            uint256.Parse("b42df707a3d876b24a22b0199e18dc39aba2eafa6dbeaaf9dd23d925bb379c59"),
        };
    }
}
