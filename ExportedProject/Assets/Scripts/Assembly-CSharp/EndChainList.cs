using MAI2System;
using UI.DaisyChainList;

public class EndChainList : DaisyChainList
{
	public override void Deploy()
	{
		RemoveAll();
		StringChainCard chain = GetChain<StringChainCard>();
		chain.Prepare(ConstParameter.SymboleChar_End);
		chain.ChangeSize(true);
		SetSpot(5, chain);
		base.Deploy();
	}
}
